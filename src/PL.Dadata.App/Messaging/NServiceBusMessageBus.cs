using NServiceBus;
using PL.Dadata.Domain.Abstractions;

namespace PL.Dadata.App.Messaging;

public sealed class NServiceBusMessageBus : IMessageBus
{
    private IMessageHandlerContext? _context;

    public void Bind(IMessageHandlerContext context)
    {
        _context = context;
    }

    public Task ReplyAsync<T>(T message, CancellationToken cancellationToken = default)
    {
        return GetContext().Reply(message!);
    }

    public Task SendAsync<T>(T message, CancellationToken cancellationToken = default)
    {
        return GetContext().Send(message!);
    }

    public Task PublishAsync<T>(T message, CancellationToken cancellationToken = default)
    {
        return GetContext().Publish(message!);
    }

    private IMessageHandlerContext GetContext()
    {
        return _context ?? throw new InvalidOperationException("Контекст NServiceBus не привязан к текущему scope.");
    }
}
