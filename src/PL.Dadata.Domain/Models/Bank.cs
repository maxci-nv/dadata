namespace PL.Dadata.Domain.Models;

public sealed class Bank
{
    public string Bic { get; init; } = string.Empty;
    public string? Swift { get; init; }
    public string? Inn { get; init; }
    public string? Kpp { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? PaymentName { get; init; }
    public string? CorrespondentAccount { get; init; }
    public string? RegistrationNumber { get; init; }
    public string? Address { get; init; }
    public string? Status { get; init; }
}
