using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CompuCare.Platform.Quotations.Application.Internal.OutboundServices;
using CompuCare.Platform.Quotations.Infrastructure.Payments.Stripe.Configuration;
using CompuCare.Platform.Quotations.Interfaces.Acl;
using Microsoft.Extensions.Options;

namespace CompuCare.Platform.Quotations.Infrastructure.Payments.Stripe.Services;

/// <summary>
///     Charges card payment methods through Stripe in test mode. Card numbers never reach CompuCare: the
///     browser sends them to Stripe.js, which returns a PaymentMethod id (<c>pm_...</c>) that the API confirms
///     in a single PaymentIntent request.
/// </summary>
public class StripePaymentGateway(
    HttpClient httpClient,
    IOptions<StripeSettings> options,
    ILogger<StripePaymentGateway> logger) : IPaymentGateway
{
    private readonly StripeSettings _settings = options.Value;

    public async Task<PaymentOutcome> ChargeAsync(PaymentChargeRequest request, CancellationToken cancellationToken)
    {
        // Test mode only: a live key (sk_live_) or a missing key never reaches Stripe.
        if (!_settings.IsTestModeConfigured)
        {
            logger.LogWarning("Stripe test secret key is not configured; the payment was not sent.");
            return new PaymentOutcome(EPaymentOutcomeStatus.GatewayUnavailable, null, null);
        }

        if (request.Amount <= 0 || string.IsNullOrWhiteSpace(request.SourceToken) ||
            string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
            return new PaymentOutcome(EPaymentOutcomeStatus.InvalidData, null, null);

        var amountInCents = (long)Math.Round(request.Amount * 100m, MidpointRounding.AwayFromZero);
        var fields = new List<KeyValuePair<string, string>>
        {
            new("amount", amountInCents.ToString(CultureInfo.InvariantCulture)),
            new("currency", _settings.Currency),
            new("payment_method", request.SourceToken.Trim()),
            new("confirm", "true"),
            new("automatic_payment_methods[enabled]", "true"),
            new("automatic_payment_methods[allow_redirects]", "never"),
            new("description", request.Description.Length > 200 ? request.Description[..200] : request.Description),
            new("receipt_email", request.Email.Trim())
        };
        fields.AddRange(request.Metadata.Select(item => new KeyValuePair<string, string>($"metadata[{item.Key}]", item.Value)));

        using var message = new HttpRequestMessage(HttpMethod.Post, "payment_intents");
        message.Headers.Authorization = new AuthenticationHeaderValue("Basic",
            Convert.ToBase64String(Encoding.ASCII.GetBytes(_settings.SecretKey + ":")));
        message.Content = new FormUrlEncodedContent(fields);

        try
        {
            using var response = await httpClient.SendAsync(message, cancellationToken);
            var payload = await response.Content.ReadFromJsonAsync<StripeResponse>(cancellationToken);

            if (response.IsSuccessStatusCode && payload?.Object == "payment_intent")
            {
                if (payload.Status == "succeeded" && !string.IsNullOrEmpty(payload.Id))
                    return new PaymentOutcome(EPaymentOutcomeStatus.Approved, payload.Id, null);

                // Test cards that require 3D Secure need a browser redirect, which this flow does not support.
                logger.LogInformation("Stripe payment intent {Id} ended in status {Status}.", payload.Id, payload.Status);
                return new PaymentOutcome(EPaymentOutcomeStatus.Declined, null, payload.Status);
            }

            var error = payload?.Error;
            logger.LogInformation("Stripe did not approve the test payment: {Type} {Code} {DeclineCode} {Message}",
                error?.Type, error?.Code, error?.DeclineCode, error?.Message);

            // A rejected or revoked secret key is a configuration problem, not a problem with the card.
            if (response.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
                return new PaymentOutcome(EPaymentOutcomeStatus.GatewayUnavailable, null, error?.Code);

            return error?.Type == "card_error"
                ? new PaymentOutcome(EPaymentOutcomeStatus.Declined, null, error.DeclineCode ?? error.Code)
                : new PaymentOutcome(EPaymentOutcomeStatus.InvalidData, null, error?.Code);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException
                                              or JsonException or NotSupportedException)
        {
            logger.LogError(exception, "Stripe could not be reached.");
            return new PaymentOutcome(EPaymentOutcomeStatus.GatewayUnavailable, null, null);
        }
    }

    private record StripeResponse(
        [property: JsonPropertyName("object")] string? Object,
        [property: JsonPropertyName("id")] string? Id,
        [property: JsonPropertyName("status")] string? Status,
        [property: JsonPropertyName("error")] StripeError? Error);

    private record StripeError(
        [property: JsonPropertyName("type")] string? Type,
        [property: JsonPropertyName("code")] string? Code,
        [property: JsonPropertyName("decline_code")] string? DeclineCode,
        [property: JsonPropertyName("message")] string? Message);
}
