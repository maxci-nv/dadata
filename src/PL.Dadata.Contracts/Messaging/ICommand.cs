namespace PL.Dadata.Contracts.Messaging;

public interface ICommand
{
    Guid MessageId { get; }
    DateTimeOffset CreatedAt { get; }
}
