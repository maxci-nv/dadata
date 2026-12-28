using PL.Dadata.Contracts.Commands;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.App.Messaging.Handlers;

public sealed class GetBankByBicHandler : IMessageHandler<GetBankByBicCommand>
{
    private readonly IDadataService _dadataService;

    public GetBankByBicHandler(IDadataService dadataService)
    {
        _dadataService = dadataService;
    }

    public async Task HandleAsync(GetBankByBicCommand message, CancellationToken cancellationToken = default)
    {
        await _dadataService.GetBankByBicAsync(message.Bic, cancellationToken);
    }
}
