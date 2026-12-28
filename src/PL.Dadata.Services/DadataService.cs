using Microsoft.Extensions.Logging;
using PL.Dadata.Contracts.Messages;
using PL.Dadata.Domain.Abstractions;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.Services;

public sealed class DadataService : IDadataService
{
    private readonly IDadataClient _dadataClient;
    private readonly IMessageBus _messageBus;
    private readonly ILogger<DadataService> _logger;

    public DadataService(IDadataClient dadataClient, IMessageBus messageBus, ILogger<DadataService> logger)
    {
        _dadataClient = dadataClient;
        _messageBus = messageBus;
        _logger = logger;
    }

    public async Task ProcessOrganizationByInnAsync(string inn, string? kpp = null, CancellationToken cancellationToken = default)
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
            await _messageBus.ReplyAsync(new OrganizationNotFoundResponse(
                MessageId: Guid.NewGuid(),
                CreatedAt: DateTimeOffset.UtcNow,
                Inn: inn.Trim(),
                Kpp: kpp?.Trim(),
                Reason: "Организация не найдена."), cancellationToken);
            return;
        }

        _logger.LogInformation("Организация найдена: {Name} (ИНН={Inn}, КПП={Kpp}).", organization.Name, organization.Inn, organization.Kpp);
        await _messageBus.ReplyAsync(new OrganizationFetchedResponse(
            MessageId: Guid.NewGuid(),
            CreatedAt: DateTimeOffset.UtcNow,
            Inn: organization.Inn,
            Kpp: organization.Kpp,
            Name: organization.Name,
            FullName: organization.FullName,
            Address: organization.Address,
            Status: organization.Status,
            Found: true), cancellationToken);
    }

    public async Task ProcessBankByBicAsync(string bic, CancellationToken cancellationToken = default)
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
            await _messageBus.ReplyAsync(new BankNotFoundResponse(
                MessageId: Guid.NewGuid(),
                CreatedAt: DateTimeOffset.UtcNow,
                Bic: bic.Trim(),
                Reason: "Банк не найден."), cancellationToken);
            return;
        }

        _logger.LogInformation("Банк найден: {Name} (БИК={Bic}).", bank.Name, bank.Bic);
        await _messageBus.ReplyAsync(new BankFetchedResponse(
            MessageId: Guid.NewGuid(),
            CreatedAt: DateTimeOffset.UtcNow,
            Bic: bank.Bic,
            Name: bank.Name,
            CorrespondentAccount: bank.CorrespondentAccount,
            Address: bank.Address,
            Status: bank.Status,
            Found: true), cancellationToken);
    }

    public async Task ProcessBalanceAsync(string accountId, CancellationToken cancellationToken = default)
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
            await _messageBus.ReplyAsync(new BalanceNotFoundResponse(
                MessageId: Guid.NewGuid(),
                CreatedAt: DateTimeOffset.UtcNow,
                AccountId: accountId.Trim(),
                Reason: "Баланс не найден."), cancellationToken);
            return;
        }

        _logger.LogInformation("Баланс получен: {Amount} {Currency} (счет={AccountId}).", balance.Amount, balance.Currency, balance.AccountId);
        await _messageBus.ReplyAsync(new BalanceFetchedResponse(
            MessageId: Guid.NewGuid(),
            CreatedAt: DateTimeOffset.UtcNow,
            AccountId: balance.AccountId,
            Amount: balance.Amount,
            Currency: balance.Currency,
            AsOf: balance.AsOf,
            Found: true), cancellationToken);
    }
}
