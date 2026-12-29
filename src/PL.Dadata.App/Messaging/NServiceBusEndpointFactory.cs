using NServiceBus;
using PL.Dadata.Domain.Options;

namespace PL.Dadata.App.Messaging;

public static class NServiceBusEndpointFactory
{
    public static Func<IConfiguration, EndpointConfiguration> CreateEndpoint { get; set; } = CreateRabbitMq;

    public static EndpointConfiguration Create(IConfiguration configuration)
    {
        return CreateEndpoint(configuration);
    }

    public static EndpointConfiguration CreateRabbitMq(IConfiguration configuration)
    {
        var endpointConfiguration = CreateBase();
        ConfigureRabbitMqTransport(endpointConfiguration, configuration);
        return endpointConfiguration;
    }

    public static EndpointConfiguration CreateLearning(IConfiguration configuration)
    {
        var endpointConfiguration = CreateBase();

        var storageDirectory = configuration["NServiceBus:LearningTransportStorageDirectory"];
        if (string.IsNullOrWhiteSpace(storageDirectory))
        {
            storageDirectory = Path.Combine(Path.GetTempPath(), "pl-dadata-learning-transport");
        }

        endpointConfiguration.UseTransport(new LearningTransport
        {
            StorageDirectory = storageDirectory
        });

        return endpointConfiguration;
    }

    private static EndpointConfiguration CreateBase()
    {
        var endpointConfiguration = new EndpointConfiguration("PL.Dadata.App");
        endpointConfiguration.UseSerialization<SystemJsonSerializer>();

        var conventions = endpointConfiguration.Conventions();
        conventions.DefiningCommandsAs(type => type.Namespace != null && type.Namespace.Contains(".Contracts.Commands"));
        conventions.DefiningMessagesAs(type => type.Namespace != null && type.Namespace.Contains(".Contracts.Messages"));

        return endpointConfiguration;
    }

    private static void ConfigureRabbitMqTransport(EndpointConfiguration endpointConfiguration, IConfiguration configuration)
    {
        var rabbitMqOptions = configuration.GetSection(RabbitMqOptions.SectionName).Get<RabbitMqOptions>() ?? new RabbitMqOptions();

        var transport = new RabbitMQTransport(
            RoutingTopology.Conventional(QueueType.Quorum, useDurableEntities: true),
            $"host={rabbitMqOptions.HostName};port={rabbitMqOptions.Port};username={rabbitMqOptions.UserName};password={rabbitMqOptions.Password};virtualhost={rabbitMqOptions.VirtualHost}");

        endpointConfiguration.UseTransport(transport);
        endpointConfiguration.EnableInstallers();
    }
}
