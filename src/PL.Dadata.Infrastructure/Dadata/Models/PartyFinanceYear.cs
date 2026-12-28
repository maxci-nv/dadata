namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class PartyFinanceYear
{
    public int? Year { get; set; }
    public List<PartyFinanceMetric>? Metrics { get; set; }
}
