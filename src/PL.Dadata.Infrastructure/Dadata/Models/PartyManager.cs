namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class PartyManager
{
    public string? Ogrn { get; set; }
    public string? Inn { get; set; }
    public string? Name { get; set; }
    public PartyFio? Fio { get; set; }
    public string? Post { get; set; }
    public string? Hid { get; set; }
    public string? Type { get; set; }
    public DateTimeOffset? StartDate { get; set; }
    public PartyInvalidity? Invalidity { get; set; }
}
