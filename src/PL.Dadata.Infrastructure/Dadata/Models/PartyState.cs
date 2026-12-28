namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class PartyState
{
    public string? Status { get; set; }
    public string? Code { get; set; }
    public DateTimeOffset? ActualityDate { get; set; }
    public DateTimeOffset? RegistrationDate { get; set; }
    public DateTimeOffset? LiquidationDate { get; set; }
}
