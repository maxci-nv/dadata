namespace PL.Dadata.Domain.Models;

public sealed class OrganizationDocuments
{
    public OrganizationDocument? FtsRegistration { get; init; }
    public OrganizationDocument? FtsReport { get; init; }
    public OrganizationDocument? PfRegistration { get; init; }
    public OrganizationDocument? SifRegistration { get; init; }
    public OrganizationSmbDocument? Smb { get; init; }
}
