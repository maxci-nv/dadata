using PL.Dadata.Contracts.Messaging;

namespace PL.Dadata.Contracts.Commands;

public sealed record GetBankByBicCommand(
    Guid MessageId,
    DateTimeOffset CreatedAt,
    string Bic) : ICommand;
