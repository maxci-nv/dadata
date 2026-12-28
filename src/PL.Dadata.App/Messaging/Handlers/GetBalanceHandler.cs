using PL.Dadata.Contracts.Commands;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.App.Messaging.Handlers;

public sealed class GetBalanceHandler : IMessageHandler<GetBalanceCommand>
{
    private readonly IDadataService _dadataService;

    public GetBalanceHandler(IDadataService dadataService)
    {
        _dadataService = dadataService;
    }

    public async Task HandleAsync(GetBalanceCommand message, CancellationToken cancellationToken = default)
    {
        await _dadataService.GetCurrentBalanceAsync(message.AccountId, cancellationToken);
    }
}
