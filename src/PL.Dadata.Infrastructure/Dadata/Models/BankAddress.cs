namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class BankAddress
{
    public string? Value { get; set; }
    public string? UnrestrictedValue { get; set; }
    public string? Source { get; set; }
    public string? QualityCheck { get; set; }
    public AddressData? Data { get; set; }
}
