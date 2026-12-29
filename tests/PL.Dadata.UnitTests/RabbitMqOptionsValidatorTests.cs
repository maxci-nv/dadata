using PL.Dadata.Domain.Options;

namespace PL.Dadata.UnitTests;

public sealed class RabbitMqOptionsValidatorTests
{
    [Fact]
    public void Validate_WhenOptionsAreValid_ReturnsSuccess()
    {
        var validator = new RabbitMqOptionsValidator();
        var options = new RabbitMqOptions
        {
            HostName = "localhost",
            Port = 5672,
            UserName = "guest",
            Password = "guest",
            VirtualHost = "/",
            OrganizationRequestsQueue = "dadata.organization.requests",
            BankRequestsQueue = "dadata.bank.requests",
            BalanceRequestsQueue = "dadata.balance.requests"
        };

        var result = validator.Validate(null, options);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_WhenRequiredFieldsMissing_ReturnsFail()
    {
        var validator = new RabbitMqOptionsValidator();
        var options = new RabbitMqOptions
        {
            HostName = "",
            Port = 0,
            UserName = "",
            Password = "",
            VirtualHost = "",
            OrganizationRequestsQueue = "",
            BankRequestsQueue = "",
            BalanceRequestsQueue = ""
        };

        var result = validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.NotNull(result.FailureMessage);
        Assert.Contains("RabbitMq:HostName", result.FailureMessage);
        Assert.Contains("RabbitMq:Port", result.FailureMessage);
        Assert.Contains("RabbitMq:OrganizationRequestsQueue", result.FailureMessage);
    }
}
