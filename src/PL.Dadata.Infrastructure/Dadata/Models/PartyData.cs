namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class PartyData
{
    public string? Inn { get; set; }
    public string? Kpp { get; set; }
    public string? Ogrn { get; set; }
    public PartyName? Name { get; set; }
    public PartyAddress? Address { get; set; }
    public PartyState? State { get; set; }
}
