namespace PL.Dadata.Domain.Models;

public sealed class OrganizationSmbDocument
{
    public string? Type { get; init; }
    public string? Category { get; init; }
    public DateTimeOffset? IssueDate { get; init; }
}
