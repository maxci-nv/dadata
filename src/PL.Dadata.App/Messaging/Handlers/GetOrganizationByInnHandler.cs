using PL.Dadata.Contracts.Commands;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.App.Messaging.Handlers;

public sealed class GetOrganizationByInnHandler : IMessageHandler<GetOrganizationByInnCommand>
{
    private readonly IDadataService _dadataService;

    public GetOrganizationByInnHandler(IDadataService dadataService)
    {
        _dadataService = dadataService;
    }

    public async Task HandleAsync(GetOrganizationByInnCommand message, CancellationToken cancellationToken = default)
    {
        await _dadataService.GetOrganizationByInnAsync(message.Inn, message.Kpp, cancellationToken);
    }
}
