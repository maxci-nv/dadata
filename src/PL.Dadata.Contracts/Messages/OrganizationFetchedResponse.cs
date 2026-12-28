using PL.Dadata.Contracts.Messaging;

namespace PL.Dadata.Contracts.Messages;

public sealed record OrganizationFetchedResponse(
    Guid MessageId,
    DateTimeOffset CreatedAt,
    string Inn,
    string? Kpp,
    string? Name,
    string? FullName,
    string? Address,
    string? Status,
    bool Found,
    string? Error = null) : IMessage;
