namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class BalanceResponse
{
    public string? AccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Currency { get; set; }
    public DateTimeOffset? AsOf { get; set; }
}
