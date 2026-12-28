using PL.Dadata.Contracts.Messaging;

namespace PL.Dadata.Contracts.Messages;

public sealed record BankFetchedResponse(
    Guid MessageId,
    DateTimeOffset CreatedAt,
    string Bic,
    string? Name,
    string? CorrespondentAccount,
    string? Address,
    string? Status,
    bool Found,
    string? Error = null) : IMessage;
