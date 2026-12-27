using PL.Dadata.Domain.Models;

namespace PL.Dadata.Services.Abstractions;

public interface IDadataService
{
    Task<Organization?> GetOrganizationByInnAsync(string inn, string? kpp = null, CancellationToken cancellationToken = default);
    Task<Bank?> GetBankByBicAsync(string bic, CancellationToken cancellationToken = default);
    Task<Balance?> GetCurrentBalanceAsync(string accountId, CancellationToken cancellationToken = default);
}
