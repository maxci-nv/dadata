using PL.Dadata.Contracts.Messaging;

namespace PL.Dadata.Contracts.Commands;

public sealed record GetBalanceCommand(
    Guid MessageId,
    DateTimeOffset CreatedAt,
    string AccountId) : ICommand;
