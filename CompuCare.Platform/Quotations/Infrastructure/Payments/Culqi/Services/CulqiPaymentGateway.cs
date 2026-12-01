using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using CompuCare.Platform.Quotations.Application.Internal.OutboundServices;
using CompuCare.Platform.Quotations.Infrastructure.Payments.Culqi.Configuration;
using CompuCare.Platform.Quotations.Interfaces.Acl;
using Microsoft.Extensions.Options;

namespace CompuCare.Platform.Quotations.Infrastructure.Payments.Culqi.Services;

/// <summary>
///     Charges card tokens through the Culqi API in sandbox mode. Card numbers never reach CompuCare:
///     the browser sends them to Culqi Checkout, which returns a one-time token.
/// </summary>
public class CulqiPaymentGateway(
    HttpClient httpClient,
    IOptions<CulqiSettings> options,
    ILogger<CulqiPaymentGateway> logger) : IPaymentGateway
{
    private readonly CulqiSettings _settings = options.Value;

    public async Task<PaymentOutcome> ChargeAsync(PaymentChargeRequest request, CancellationToken cancellationToken)
    {
        // Sandbox only: a live key (sk_live_) or a missing key never reaches Culqi.
        if (!_settings.IsSandboxConfigured)
        {
            logger.LogWarning("Culqi sandbox secret key is not configured; the charge was not sent.");
            return new PaymentOutcome(EPaymentOutcomeStatus.GatewayUnavailable, null, null);
        }

        if (request.Amount <= 0 || string.IsNullOrWhiteSpace(request.SourceToken) ||
            string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
            return new PaymentOutcome(EPaymentOutcomeStatus.InvalidData, null, null);

        var amountInCents = (long)Math.Round(request.Amount * 100m, MidpointRounding.AwayFromZero);
        var description = request.Description.Length > 80 ? request.Description[..80] : request.Description;
        var body = new CulqiChargeBody(amountInCents.ToString(CultureInfo.InvariantCulture),
            _settings.CurrencyCode, request.Email.Trim(), request.SourceToken.Trim(), description, request.Metadata);

        using var message = new HttpRequestMessage(HttpMethod.Post, "charges");
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.SecretKey);
        message.Content = JsonContent.Create(body);

        try
        {
            using var response = await httpClient.SendAsync(message, cancellationToken);
            var payload = await response.Content.ReadFromJsonAsync<CulqiResponse>(cancellationToken);

            if (response.IsSuccessStatusCode && payload?.Object == "charge" && !string.IsNullOrEmpty(payload.Id))
                return new PaymentOutcome(EPaymentOutcomeStatus.Approved, payload.Id, null);

            logger.LogInformation("Culqi did not approve the sandbox charge: {Type} {Code} {DeclineCode} {Message}",
                payload?.Type, payload?.Code, payload?.DeclineCode, payload?.MerchantMessage);

            return payload?.Type == "card_error"
                ? new PaymentOutcome(EPaymentOutcomeStatus.Declined, null, payload.DeclineCode ?? payload.Code)
                : new PaymentOutcome(EPaymentOutcomeStatus.InvalidData, null, payload?.Code);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException
                                              or JsonException or NotSupportedException)
        {
            logger.LogError(exception, "Culqi sandbox could not be reached.");
            return new PaymentOutcome(EPaymentOutcomeStatus.GatewayUnavailable, null, null);
        }
    }

    private record CulqiChargeBody(
        [property: JsonPropertyName("amount")] string Amount,
        [property: JsonPropertyName("currency_code")] string CurrencyCode,
        [property: JsonPropertyName("email")] string Email,
        [property: JsonPropertyName("source_id")] string SourceId,
        [property: JsonPropertyName("description")] string Description,
        [property: JsonPropertyName("metadata")] IReadOnlyDictionary<string, string> Metadata);

    private record CulqiResponse(
        [property: JsonPropertyName("object")] string? Object,
        [property: JsonPropertyName("id")] string? Id,
        [property: JsonPropertyName("type")] string? Type,
        [property: JsonPropertyName("code")] string? Code,
        [property: JsonPropertyName("decline_code")] string? DeclineCode,
        [property: JsonPropertyName("merchant_message")] string? MerchantMessage);
}
