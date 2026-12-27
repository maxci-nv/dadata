using PL.Dadata.Domain.Models;

namespace PL.Dadata.Domain.Abstractions;

public interface IDadataClient
{
    Task<Organization?> FindOrganizationByInnAsync(string inn, string? kpp = null, CancellationToken cancellationToken = default);
    Task<Bank?> FindBankByBicAsync(string bic, CancellationToken cancellationToken = default);
    Task<Balance?> GetBalanceAsync(string accountId, CancellationToken cancellationToken = default);
}
