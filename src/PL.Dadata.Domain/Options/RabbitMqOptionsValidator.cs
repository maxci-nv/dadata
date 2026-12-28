using Microsoft.Extensions.Options;

namespace PL.Dadata.Domain.Options;

public sealed class RabbitMqOptionsValidator : IValidateOptions<RabbitMqOptions>
{
    public ValidateOptionsResult Validate(string? name, RabbitMqOptions options)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.HostName))
        {
            failures.Add("RabbitMq:HostName не задан.");
        }

        if (options.Port is <= 0 or > 65535)
        {
            failures.Add("RabbitMq:Port должен быть в диапазоне 1..65535.");
        }

        if (string.IsNullOrWhiteSpace(options.UserName))
        {
            failures.Add("RabbitMq:UserName не задан.");
        }

        if (string.IsNullOrWhiteSpace(options.Password))
        {
            failures.Add("RabbitMq:Password не задан.");
        }

        if (string.IsNullOrWhiteSpace(options.VirtualHost))
        {
            failures.Add("RabbitMq:VirtualHost не задан.");
        }

        if (string.IsNullOrWhiteSpace(options.OrganizationRequestsQueue))
        {
            failures.Add("RabbitMq:OrganizationRequestsQueue не задана.");
        }

        if (string.IsNullOrWhiteSpace(options.BankRequestsQueue))
        {
            failures.Add("RabbitMq:BankRequestsQueue не задана.");
        }

        if (string.IsNullOrWhiteSpace(options.BalanceRequestsQueue))
        {
            failures.Add("RabbitMq:BalanceRequestsQueue не задана.");
        }

        return failures.Count > 0
            ? ValidateOptionsResult.Fail(failures)
            : ValidateOptionsResult.Success;
    }
}
