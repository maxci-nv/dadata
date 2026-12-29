using NServiceBus;
using PL.Dadata.Contracts.Commands;
using PL.Dadata.Domain.Abstractions;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.App.Messaging.Handlers;

public sealed class GetBalanceHandler : IHandleMessages<GetBalanceCommand>
{
    private readonly IDadataService _dadataService;
    private readonly IMessageBusBinder _messageBusBinder;

    public GetBalanceHandler(IDadataService dadataService, IMessageBusBinder messageBusBinder)
    {
        _dadataService = dadataService;
        _messageBusBinder = messageBusBinder;
    }

    public async Task Handle(GetBalanceCommand message, IMessageHandlerContext context)
    {
        _messageBusBinder.Bind(context);
        await _dadataService.ProcessBalanceAsync(message.AccountId, context.CancellationToken);
    }
}
