using PL.Dadata.Contracts.Messaging;

namespace PL.Dadata.Contracts.Messages;

public sealed record BankNotFoundResponse(
    Guid MessageId,
    DateTimeOffset CreatedAt,
    string Bic,
    string Reason) : IMessage;
