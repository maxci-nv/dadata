namespace PL.Dadata.Services.Abstractions;

public interface IDadataService
{
    Task ProcessOrganizationByInnAsync(string inn, string? kpp = null, CancellationToken cancellationToken = default);
    Task ProcessBankByBicAsync(string bic, CancellationToken cancellationToken = default);
    Task ProcessBalanceAsync(string accountId, CancellationToken cancellationToken = default);
}
