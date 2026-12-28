namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class PartyDocument
{
    public string? Type { get; set; }
    public string? Series { get; set; }
    public string? Number { get; set; }
    public DateTimeOffset? IssueDate { get; set; }
    public string? IssueAuthority { get; set; }
}
