namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class BankData
{
    public string? Bic { get; set; }
    public string? Swift { get; set; }
    public string? Inn { get; set; }
    public string? Kpp { get; set; }
    public BankName? Name { get; set; }
    public string? CorrespondentAccount { get; set; }
    public string? RegistrationNumber { get; set; }
    public BankAddress? Address { get; set; }
    public BankState? State { get; set; }
}
