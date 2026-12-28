using PL.Dadata.Contracts.Messaging;

namespace PL.Dadata.Contracts.Messages;

public sealed record BalanceFetchedResponse(
    Guid MessageId,
    DateTimeOffset CreatedAt,
    string AccountId,
    decimal? Amount,
    string? Currency,
    DateTimeOffset? AsOf,
    bool Found,
    string? Error = null) : IMessage;
