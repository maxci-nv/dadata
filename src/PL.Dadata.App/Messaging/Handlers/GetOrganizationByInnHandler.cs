using Microsoft.Extensions.Logging;
using PL.Dadata.Contracts.Commands;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.App.Messaging.Handlers;

public sealed class GetOrganizationByInnHandler : IMessageHandler<GetOrganizationByInnCommand>
{
    private readonly IDadataService _dadataService;
    private readonly ILogger<GetOrganizationByInnHandler> _logger;

    public GetOrganizationByInnHandler(IDadataService dadataService, ILogger<GetOrganizationByInnHandler> logger)
    {
        _dadataService = dadataService;
        _logger = logger;
    }

    public async Task HandleAsync(GetOrganizationByInnCommand message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Обработка команды получения организации. MessageId={MessageId}, Inn={Inn}", message.MessageId, message.Inn);

        var organization = await _dadataService.GetOrganizationByInnAsync(message.Inn, message.Kpp, cancellationToken);

        if (organization is null)
        {
            _logger.LogWarning("Организация по ИНН {Inn} не найдена. MessageId={MessageId}", message.Inn, message.MessageId);
            return;
        }

        _logger.LogInformation(
            "Организация найдена: {Name} (ИНН={Inn}, КПП={Kpp}). MessageId={MessageId}",
            organization.Name,
            organization.Inn,
            organization.Kpp,
            message.MessageId);

        // TODO: опубликовать OrganizationFetchedEvent в RabbitMQ.
    }
}
