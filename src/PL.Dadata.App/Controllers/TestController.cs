using Microsoft.AspNetCore.Mvc;
using NServiceBus;
using PL.Dadata.Contracts.Commands;

namespace PL.Dadata.App.Controllers;

[ApiController]
[Route("api/test")]
public sealed class TestController : ControllerBase
{
    private readonly IMessageSession _messageSession;

    public TestController(IMessageSession messageSession)
    {
        _messageSession = messageSession;
    }

    [HttpPost("organization")]
    public async Task<IActionResult> SendOrganizationRequest([FromQuery] string inn, [FromQuery] string? kpp, CancellationToken cancellationToken)
    {
        var command = new GetOrganizationByInnCommand(
            MessageId: Guid.NewGuid(),
            CreatedAt: DateTimeOffset.UtcNow,
            Inn: inn,
            Kpp: kpp);

        await _messageSession.SendLocal(command, cancellationToken);
        return Accepted();
    }

    [HttpPost("bank")]
    public async Task<IActionResult> SendBankRequest([FromQuery] string bic, CancellationToken cancellationToken)
    {
        var command = new GetBankByBicCommand(
            MessageId: Guid.NewGuid(),
            CreatedAt: DateTimeOffset.UtcNow,
            Bic: bic);

        await _messageSession.SendLocal(command, cancellationToken);
        return Accepted();
    }

    [HttpPost("balance")]
    public async Task<IActionResult> SendBalanceRequest([FromQuery] string accountId, CancellationToken cancellationToken)
    {
        var command = new GetBalanceCommand(
            MessageId: Guid.NewGuid(),
            CreatedAt: DateTimeOffset.UtcNow,
            AccountId: accountId);

        await _messageSession.SendLocal(command, cancellationToken);
        return Accepted();
    }
}
