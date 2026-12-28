using NServiceBus;
using PL.Dadata.App.Messaging;
using PL.Dadata.Contracts.Commands;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.App.Messaging.Handlers;

public sealed class GetBalanceHandler : IHandleMessages<GetBalanceCommand>
{
    private readonly IDadataService _dadataService;
    private readonly NServiceBusMessageBus _messageBus;

    public GetBalanceHandler(IDadataService dadataService, NServiceBusMessageBus messageBus)
    {
        _dadataService = dadataService;
        _messageBus = messageBus;
    }

    public async Task Handle(GetBalanceCommand message, IMessageHandlerContext context)
    {
        _messageBus.Bind(context);
        await _dadataService.ProcessBalanceAsync(message.AccountId, context.CancellationToken);
    }
}
