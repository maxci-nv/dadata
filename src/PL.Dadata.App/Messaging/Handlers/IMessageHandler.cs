namespace PL.Dadata.App.Messaging.Handlers;

public interface IMessageHandler<in TMessage>
{
    Task HandleAsync(TMessage message, CancellationToken cancellationToken = default);
}
