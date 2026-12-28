namespace PL.Dadata.Domain.Options;

public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";

    public string OrganizationRequestsQueue { get; set; } = "dadata.organization.requests";
    public string BankRequestsQueue { get; set; } = "dadata.bank.requests";
    public string BalanceRequestsQueue { get; set; } = "dadata.balance.requests";
}
