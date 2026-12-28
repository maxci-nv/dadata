using PL.Dadata.Contracts.Messaging;

namespace PL.Dadata.Contracts.Messages;

public sealed record OrganizationNotFoundResponse(
    Guid MessageId,
    DateTimeOffset CreatedAt,
    string Inn,
    string? Kpp,
    string Reason) : IMessage;
