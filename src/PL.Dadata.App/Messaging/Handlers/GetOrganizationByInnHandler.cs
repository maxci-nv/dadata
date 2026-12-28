using NServiceBus;
using PL.Dadata.App.Messaging;
using PL.Dadata.Contracts.Commands;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.App.Messaging.Handlers;

public sealed class GetOrganizationByInnHandler : IHandleMessages<GetOrganizationByInnCommand>
{
    private readonly IDadataService _dadataService;
    private readonly NServiceBusMessageBus _messageBus;

    public GetOrganizationByInnHandler(IDadataService dadataService, NServiceBusMessageBus messageBus)
    {
        _dadataService = dadataService;
        _messageBus = messageBus;
    }

    public async Task Handle(GetOrganizationByInnCommand message, IMessageHandlerContext context)
    {
        _messageBus.Bind(context);
        await _dadataService.ProcessOrganizationByInnAsync(message.Inn, message.Kpp, context.CancellationToken);
    }
}
