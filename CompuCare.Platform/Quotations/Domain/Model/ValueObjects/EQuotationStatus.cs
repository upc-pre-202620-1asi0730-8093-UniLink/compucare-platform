namespace CompuCare.Platform.Quotations.Domain.Model.ValueObjects;

/// <summary>
///     The lifecycle of a quotation. <see cref="Paid" /> is reached through a Culqi sandbox charge;
///     <see cref="PaidSimulated" /> is kept only for quotations recorded before the gateway existed.
/// </summary>
public enum EQuotationStatus
{
    Pending,
    Approved,
    Rejected,
    PaidSimulated,
    Paid
}
