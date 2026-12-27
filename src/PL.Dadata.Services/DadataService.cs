using Microsoft.Extensions.Logging;
using PL.Dadata.Domain.Abstractions;
using PL.Dadata.Domain.Models;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.Services;

public sealed class DadataService : IDadataService
{
    private readonly IDadataClient _dadataClient;
    private readonly ILogger<DadataService> _logger;

    public DadataService(IDadataClient dadataClient, ILogger<DadataService> logger)
    {
        _dadataClient = dadataClient;
        _logger = logger;
    }

    public async Task<Organization?> GetOrganizationByInnAsync(string inn, string? kpp = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(inn))
        {
            throw new ArgumentException("ИНН не задан.", nameof(inn));
        }

        _logger.LogInformation("Запрос организации по ИНН {Inn}.", inn);
        return await _dadataClient.FindOrganizationByInnAsync(inn.Trim(), kpp?.Trim(), cancellationToken);
    }

    public async Task<Bank?> GetBankByBicAsync(string bic, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(bic))
        {
            throw new ArgumentException("БИК не задан.", nameof(bic));
        }

        _logger.LogInformation("Запрос банка по БИК {Bic}.", bic);
        return await _dadataClient.FindBankByBicAsync(bic.Trim(), cancellationToken);
    }

    public async Task<Balance?> GetCurrentBalanceAsync(string accountId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(accountId))
        {
            throw new ArgumentException("Идентификатор счета не задан.", nameof(accountId));
        }

        _logger.LogInformation("Запрос текущего баланса по счету {AccountId}.", accountId);
        return await _dadataClient.GetBalanceAsync(accountId.Trim(), cancellationToken);
    }
}
