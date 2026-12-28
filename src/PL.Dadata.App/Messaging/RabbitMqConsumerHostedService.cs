using Microsoft.Extensions.Options;
using PL.Dadata.Domain.Options;

namespace PL.Dadata.App.Messaging;

/// <summary>
/// Базовый hosted service для подписки на очереди RabbitMQ.
/// Точка расширения: подключить RabbitMQ.Client/MassTransit и маршрутизировать сообщения в handlers.
/// </summary>
public sealed class RabbitMqConsumerHostedService : BackgroundService
{
    private readonly ILogger<RabbitMqConsumerHostedService> _logger;
    private readonly RabbitMqOptions _options;

    public RabbitMqConsumerHostedService(
        IOptions<RabbitMqOptions> options,
        ILogger<RabbitMqConsumerHostedService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "RabbitMQ consumer запущен. Host={Host}:{Port}, VHost={VHost}, Queues=[{OrgQueue}, {BankQueue}, {BalanceQueue}]",
            _options.HostName,
            _options.Port,
            _options.VirtualHost,
            _options.OrganizationRequestsQueue,
            _options.BankRequestsQueue,
            _options.BalanceRequestsQueue);

        // TODO: создать подключение/канал RabbitMQ, объявить очереди и привязать handlers.
        // Пример маршрутизации:
        // - dadata.organization.requests -> GetOrganizationByInnHandler
        // - dadata.bank.requests         -> GetBankByBicHandler
        // - dadata.balance.requests      -> GetBalanceHandler

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
