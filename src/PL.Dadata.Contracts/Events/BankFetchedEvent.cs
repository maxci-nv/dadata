using PL.Dadata.Contracts.Messaging;

namespace PL.Dadata.Contracts.Events;

public sealed record BankFetchedEvent(
    Guid MessageId,
    DateTimeOffset CreatedAt,
    string Bic,
    string? Name,
    string? CorrespondentAccount,
    string? Address,
    string? Status,
    bool Found,
    string? Error = null) : IEvent;
