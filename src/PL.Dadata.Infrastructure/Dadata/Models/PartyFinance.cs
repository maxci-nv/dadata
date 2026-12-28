namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class PartyFinance
{
    public string? TaxSystem { get; set; }
    public decimal? Income { get; set; }
    public decimal? Expense { get; set; }
    public decimal? Revenue { get; set; }
    public decimal? Debt { get; set; }
    public decimal? Penalty { get; set; }
    public int? Year { get; set; }
}
