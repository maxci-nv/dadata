using NServiceBus;
using PL.Dadata.Contracts.Commands;
using PL.Dadata.Domain.Abstractions;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.App.Messaging.Handlers;

public sealed class GetBankByBicHandler : IHandleMessages<GetBankByBicCommand>
{
    private readonly IDadataService _dadataService;
    private readonly IMessageBusBinder _messageBusBinder;

    public GetBankByBicHandler(IDadataService dadataService, IMessageBusBinder messageBusBinder)
    {
        _dadataService = dadataService;
        _messageBusBinder = messageBusBinder;
    }

    public async Task Handle(GetBankByBicCommand message, IMessageHandlerContext context)
    {
        _messageBusBinder.Bind(context);
        await _dadataService.ProcessBankByBicAsync(message.Bic, context.CancellationToken);
    }
}
