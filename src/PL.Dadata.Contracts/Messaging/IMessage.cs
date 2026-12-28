namespace PL.Dadata.Contracts.Messaging;

public interface IMessage
{
    Guid MessageId { get; }
    DateTimeOffset CreatedAt { get; }
}
