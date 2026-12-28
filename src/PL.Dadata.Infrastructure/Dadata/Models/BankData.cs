namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class BankData
{
    public string? Bic { get; set; }
    public string? Swift { get; set; }
    public List<string>? Swifts { get; set; }
    public string? Inn { get; set; }
    public string? Kpp { get; set; }
    public string? RegistrationNumber { get; set; }
    public string? CorrespondentAccount { get; set; }
    public List<string>? TreasuryAccounts { get; set; }
    public BankName? Name { get; set; }
    public string? PaymentCity { get; set; }
    public BankOpf? Opf { get; set; }
    public BankAddress? Address { get; set; }
    public BankState? State { get; set; }
    public string? Okpo { get; set; }
    public string? Phone { get; set; }
    public string? Rkc { get; set; }
    public BankData? Cbr { get; set; }
}
