using NServiceBus;
using PL.Dadata.App.Messaging;
using PL.Dadata.Contracts.Commands;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.App.Messaging.Handlers;

public sealed class GetBankByBicHandler : IHandleMessages<GetBankByBicCommand>
{
    private readonly IDadataService _dadataService;
    private readonly NServiceBusMessageBus _messageBus;

    public GetBankByBicHandler(IDadataService dadataService, NServiceBusMessageBus messageBus)
    {
        _dadataService = dadataService;
        _messageBus = messageBus;
    }

    public async Task Handle(GetBankByBicCommand message, IMessageHandlerContext context)
    {
        _messageBus.Bind(context);
        await _dadataService.ProcessBankByBicAsync(message.Bic, context.CancellationToken);
    }
}
