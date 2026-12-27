using PL.Dadata.Contracts.Messaging;

namespace PL.Dadata.Contracts.Commands;

public sealed record GetOrganizationByInnCommand(
    Guid MessageId,
    DateTimeOffset CreatedAt,
    string Inn,
    string? Kpp = null) : ICommand;
