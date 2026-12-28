namespace PL.Dadata.Domain.Models;

public sealed class OrganizationDocument
{
    public string? Type { get; init; }
    public string? Series { get; init; }
    public string? Number { get; init; }
    public DateTimeOffset? IssueDate { get; init; }
    public string? IssueAuthority { get; init; }
}
