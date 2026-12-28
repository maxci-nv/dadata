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
        var organization = await _dadataClient.FindOrganizationByInnAsync(inn.Trim(), kpp?.Trim(), cancellationToken);

        if (organization is null)
        {
            _logger.LogWarning("Организация по ИНН {Inn} не найдена.", inn);
            return null;
        }

        _logger.LogInformation(
            "Организация найдена: {Name} (ИНН={Inn}, КПП={Kpp}).",
            organization.Name,
            organization.Inn,
            organization.Kpp);

        return organization;
    }

    public async Task<Bank?> GetBankByBicAsync(string bic, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(bic))
        {
            throw new ArgumentException("БИК не задан.", nameof(bic));
        }

        _logger.LogInformation("Запрос банка по БИК {Bic}.", bic);
        var bank = await _dadataClient.FindBankByBicAsync(bic.Trim(), cancellationToken);

        if (bank is null)
        {
            _logger.LogWarning("Банк по БИК {Bic} не найден.", bic);
            return null;
        }

        _logger.LogInformation("Банк найден: {Name} (БИК={Bic}).", bank.Name, bank.Bic);
        return bank;
    }

    public async Task<Balance?> GetCurrentBalanceAsync(string accountId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(accountId))
        {
            throw new ArgumentException("Идентификатор счета не задан.", nameof(accountId));
        }

        _logger.LogInformation("Запрос текущего баланса по счету {AccountId}.", accountId);
        var balance = await _dadataClient.GetBalanceAsync(accountId.Trim(), cancellationToken);

        if (balance is null)
        {
            _logger.LogWarning("Баланс по счету {AccountId} не найден.", accountId);
            return null;
        }

        _logger.LogInformation(
            "Баланс получен: {Amount} {Currency} (счет={AccountId}).",
            balance.Amount,
            balance.Currency,
            balance.AccountId);

        return balance;
    }
}
