namespace PL.Dadata.Domain.Models;

public sealed class Balance
{
    public string AccountId { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "RUB";
    public DateTimeOffset AsOf { get; init; }
}
