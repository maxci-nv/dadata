namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class PartyLicense
{
    public string? Series { get; set; }
    public string? Number { get; set; }
    public string? IssueAuthority { get; set; }
    public DateTimeOffset? IssueDate { get; set; }
    public DateTimeOffset? SuspendDate { get; set; }
    public string? SuspendAuthority { get; set; }
    public DateTimeOffset? ValidFrom { get; set; }
    public DateTimeOffset? ValidTo { get; set; }
    public List<string>? Activities { get; set; }
    public List<string>? Addresses { get; set; }
}
