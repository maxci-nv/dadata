using PL.Dadata.Domain.Models;
using PL.Dadata.Infrastructure.Dadata.Models;

namespace PL.Dadata.Infrastructure.Dadata;

internal static class DadataMapper
{
    public static Organization? MapOrganization(string inn, PartySuggestion? suggestion)
    {
        var data = suggestion?.Data;
        if (data is null)
        {
            return null;
        }

        return new Organization
        {
            Inn = data.Inn ?? inn,
            Kpp = data.Kpp,
            Ogrn = data.Ogrn,
            Name = suggestion?.Value ?? data.Name?.ShortWithOpf ?? string.Empty,
            FullName = data.Name?.FullWithOpf,
            Address = data.Address?.Value,
            Status = data.State?.Status,
            Documents = MapDocuments(data.Documents)
        };
    }

    public static Bank? MapBank(string bic, BankSuggestion? suggestion)
    {
        var data = suggestion?.Data;
        if (data is null)
        {
            return null;
        }

        return new Bank
        {
            Bic = data.Bic ?? bic,
            Swift = data.Swift,
            Inn = data.Inn,
            Kpp = data.Kpp,
            Name = suggestion?.Value ?? data.Name?.Payment ?? string.Empty,
            PaymentName = data.Name?.Payment,
            CorrespondentAccount = data.CorrespondentAccount,
            RegistrationNumber = data.RegistrationNumber,
            Address = data.Address?.Value,
            Status = data.State?.Status
        };
    }

    public static Balance? MapBalance(string accountId, BalanceResponse? payload)
    {
        if (payload is null)
        {
            return null;
        }

        return new Balance
        {
            AccountId = string.IsNullOrWhiteSpace(payload.AccountId) ? accountId : payload.AccountId,
            Amount = payload.Amount,
            Currency = string.IsNullOrWhiteSpace(payload.Currency) ? "RUB" : payload.Currency,
            AsOf = payload.AsOf ?? DateTimeOffset.UtcNow
        };
    }

    private static OrganizationDocuments? MapDocuments(PartyDocuments? documents)
    {
        if (documents is null)
        {
            return null;
        }

        return new OrganizationDocuments
        {
            FtsRegistration = MapDocument(documents.FtsRegistration),
            FtsReport = MapDocument(documents.FtsReport),
            PfRegistration = MapDocument(documents.PfRegistration),
            SifRegistration = MapDocument(documents.SifRegistration),
            Smb = MapSmbDocument(documents.Smb)
        };
    }

    private static OrganizationDocument? MapDocument(PartyDocument? document)
    {
        if (document is null)
        {
            return null;
        }

        return new OrganizationDocument
        {
            Type = document.Type,
            Series = document.Series,
            Number = document.Number,
            IssueDate = document.IssueDate,
            IssueAuthority = document.IssueAuthority
        };
    }

    private static OrganizationSmbDocument? MapSmbDocument(PartySmb? document)
    {
        if (document is null)
        {
            return null;
        }

        return new OrganizationSmbDocument
        {
            Type = document.Type,
            Category = document.Category,
            IssueDate = document.IssueDate
        };
    }
}
