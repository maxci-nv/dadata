using Microsoft.Extensions.Logging;
using PL.Dadata.Contracts.Commands;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.App.Messaging.Handlers;

public sealed class GetBalanceHandler : IMessageHandler<GetBalanceCommand>
{
    private readonly IDadataService _dadataService;
    private readonly ILogger<GetBalanceHandler> _logger;

    public GetBalanceHandler(IDadataService dadataService, ILogger<GetBalanceHandler> logger)
    {
        _dadataService = dadataService;
        _logger = logger;
    }

    public async Task HandleAsync(GetBalanceCommand message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Обработка команды получения баланса. MessageId={MessageId}, AccountId={AccountId}", message.MessageId, message.AccountId);

        var balance = await _dadataService.GetCurrentBalanceAsync(message.AccountId, cancellationToken);

        if (balance is null)
        {
            _logger.LogWarning("Баланс по счету {AccountId} не найден. MessageId={MessageId}", message.AccountId, message.MessageId);
            return;
        }

        _logger.LogInformation(
            "Баланс получен: {Amount} {Currency} (счет={AccountId}). MessageId={MessageId}",
            balance.Amount,
            balance.Currency,
            balance.AccountId,
            message.MessageId);

        // TODO: опубликовать BalanceFetchedEvent в RabbitMQ.
    }
}
