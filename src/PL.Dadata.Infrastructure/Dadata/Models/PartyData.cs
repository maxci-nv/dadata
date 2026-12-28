namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class PartyData
{
    public string? Inn { get; set; }
    public string? Kpp { get; set; }
    public string? KppLargest { get; set; }
    public string? Ogrn { get; set; }
    public DateTimeOffset? OgrnDate { get; set; }
    public string? Hid { get; set; }
    public string? Type { get; set; }
    public PartyName? Name { get; set; }
    public PartyFio? Fio { get; set; }
    public string? Okato { get; set; }
    public string? Oktmo { get; set; }
    public string? Okpo { get; set; }
    public string? Okogu { get; set; }
    public string? Okfs { get; set; }
    public string? Okved { get; set; }
    public string? OkvedType { get; set; }
    public List<PartyOkved>? Okveds { get; set; }
    public PartyOpf? Opf { get; set; }
    public PartyManagement? Management { get; set; }
    public string? BranchType { get; set; }
    public string? BranchCount { get; set; }
    public PartyAddress? Address { get; set; }
    public PartyState? State { get; set; }
    public PartyFinance? Finance { get; set; }
    public List<PartyFinanceYear>? FinanceHistory { get; set; }
    public PartyCapital? Capital { get; set; }
    public PartyAuthorities? Authorities { get; set; }
    public PartyCitizenship? Citizenship { get; set; }
    public PartyDocuments? Documents { get; set; }
    public List<PartyFounder>? Founders { get; set; }
    public List<PartyManager>? Managers { get; set; }
    public List<PartyLicense>? Licenses { get; set; }
    public List<PartyPredecessor>? Predecessors { get; set; }
    public List<PartySuccessor>? Successors { get; set; }
    public List<PartyPhone>? Phones { get; set; }
    public List<PartyEmail>? Emails { get; set; }
    public int? EmployeeCount { get; set; }
    public string? Source { get; set; }
    public string? Qc { get; set; }
    public bool? Invalid { get; set; }
}
