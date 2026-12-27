using PL.Dadata.Contracts.Messaging;

namespace PL.Dadata.Contracts.Events;

public sealed record BalanceFetchedEvent(
    Guid MessageId,
    DateTimeOffset CreatedAt,
    string AccountId,
    decimal? Amount,
    string? Currency,
    DateTimeOffset? AsOf,
    bool Found,
    string? Error = null) : IEvent;
