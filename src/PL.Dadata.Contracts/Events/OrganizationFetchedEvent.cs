using PL.Dadata.Contracts.Messaging;

namespace PL.Dadata.Contracts.Events;

public sealed record OrganizationFetchedEvent(
    Guid MessageId,
    DateTimeOffset CreatedAt,
    string Inn,
    string? Kpp,
    string? Name,
    string? FullName,
    string? Address,
    string? Status,
    bool Found,
    string? Error = null) : IEvent;
