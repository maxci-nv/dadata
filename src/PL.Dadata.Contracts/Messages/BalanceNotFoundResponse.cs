using PL.Dadata.Contracts.Messaging;

namespace PL.Dadata.Contracts.Messages;

public sealed record BalanceNotFoundResponse(
    Guid MessageId,
    DateTimeOffset CreatedAt,
    string AccountId,
    string Reason) : IMessage;
