using Microsoft.Extensions.Logging;
using PL.Dadata.Contracts.Commands;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.App.Messaging.Handlers;

public sealed class GetBankByBicHandler : IMessageHandler<GetBankByBicCommand>
{
    private readonly IDadataService _dadataService;
    private readonly ILogger<GetBankByBicHandler> _logger;

    public GetBankByBicHandler(IDadataService dadataService, ILogger<GetBankByBicHandler> logger)
    {
        _dadataService = dadataService;
        _logger = logger;
    }

    public async Task HandleAsync(GetBankByBicCommand message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Обработка команды получения банка. MessageId={MessageId}, Bic={Bic}", message.MessageId, message.Bic);

        var bank = await _dadataService.GetBankByBicAsync(message.Bic, cancellationToken);

        if (bank is null)
        {
            _logger.LogWarning("Банк по БИК {Bic} не найден. MessageId={MessageId}", message.Bic, message.MessageId);
            return;
        }

        _logger.LogInformation(
            "Банк найден: {Name} (БИК={Bic}). MessageId={MessageId}",
            bank.Name,
            bank.Bic,
            message.MessageId);

        // TODO: опубликовать BankFetchedEvent в RabbitMQ.
    }
}
