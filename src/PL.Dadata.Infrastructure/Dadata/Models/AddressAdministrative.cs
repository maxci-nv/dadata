namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class AddressAdministrative
{
    public AddressPart? Area { get; set; }
    public AddressPart? City { get; set; }
    public AddressPart? CityDistrict { get; set; }
    public AddressPart? Settlement { get; set; }
    public AddressPart? PlanningStructure { get; set; }
}
