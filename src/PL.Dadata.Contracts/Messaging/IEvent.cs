namespace PL.Dadata.Contracts.Messaging;

public interface IEvent
{
    Guid MessageId { get; }
    DateTimeOffset CreatedAt { get; }
}
