namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class PartyDocuments
{
    public PartyDocument? FtsRegistration { get; set; }
    public PartyDocument? FtsReport { get; set; }
    public PartyDocument? PfRegistration { get; set; }
    public PartyDocument? SifRegistration { get; set; }
    public PartySmb? Smb { get; set; }
}
