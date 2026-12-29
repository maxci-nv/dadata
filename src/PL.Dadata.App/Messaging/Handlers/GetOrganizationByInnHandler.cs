using NServiceBus;
using PL.Dadata.Contracts.Commands;
using PL.Dadata.Domain.Abstractions;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.App.Messaging.Handlers;

public sealed class GetOrganizationByInnHandler : IHandleMessages<GetOrganizationByInnCommand>
{
    private readonly IDadataService _dadataService;
    private readonly IMessageBusBinder _messageBusBinder;

    public GetOrganizationByInnHandler(IDadataService dadataService, IMessageBusBinder messageBusBinder)
    {
        _dadataService = dadataService;
        _messageBusBinder = messageBusBinder;
    }

    public async Task Handle(GetOrganizationByInnCommand message, IMessageHandlerContext context)
    {
        _messageBusBinder.Bind(context);
        await _dadataService.ProcessOrganizationByInnAsync(message.Inn, message.Kpp, context.CancellationToken);
    }
}
