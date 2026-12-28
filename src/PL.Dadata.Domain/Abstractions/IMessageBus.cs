namespace PL.Dadata.Domain.Abstractions;

public interface IMessageBus
{
    Task ReplyAsync<T>(T message, CancellationToken cancellationToken = default);
    Task SendAsync<T>(T message, CancellationToken cancellationToken = default);
    Task PublishAsync<T>(T message, CancellationToken cancellationToken = default);
}
