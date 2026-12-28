namespace PL.Dadata.Domain.Models;

public sealed class Organization
{
    public string Inn { get; init; } = string.Empty;
    public string? Kpp { get; init; }
    public string? Ogrn { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? FullName { get; init; }
    public string? Address { get; init; }
    public string? Status { get; init; }
    public OrganizationDocuments? Documents { get; init; }
}
