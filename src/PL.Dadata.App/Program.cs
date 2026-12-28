using Microsoft.Extensions.Options;
using NServiceBus;
using PL.Dadata.App.Messaging;
using PL.Dadata.Domain.Abstractions;
using PL.Dadata.Domain.Options;
using PL.Dadata.Infrastructure;
using PL.Dadata.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IValidateOptions<RabbitMqOptions>, RabbitMqOptionsValidator>();

var rabbitSection = builder.Configuration.GetSection(RabbitMqOptions.SectionName);
builder.Services
    .AddOptions<RabbitMqOptions>()
    .Bind(rabbitSection)
    .ValidateOnStart();

var rabbitMqOptions = rabbitSection.Get<RabbitMqOptions>() ?? new RabbitMqOptions();

var endpointConfiguration = new EndpointConfiguration("PL.Dadata.App");
endpointConfiguration.UseSerialization<SystemJsonSerializer>();

var transport = new RabbitMQTransport(
    RoutingTopology.Conventional(QueueType.Quorum, useDurableEntities: true),
    $"host={rabbitMqOptions.HostName};port={rabbitMqOptions.Port};username={rabbitMqOptions.UserName};password={rabbitMqOptions.Password};virtualhost={rabbitMqOptions.VirtualHost}");

endpointConfiguration.UseTransport(transport);
endpointConfiguration.EnableInstallers();

var conventions = endpointConfiguration.Conventions();
conventions.DefiningCommandsAs(type => type.Namespace != null && type.Namespace.Contains(".Contracts.Commands"));
conventions.DefiningMessagesAs(type => type.Namespace != null && type.Namespace.Contains(".Contracts.Messages"));

builder.UseNServiceBus(endpointConfiguration);

builder.Services.AddScoped<NServiceBusMessageBus>();
builder.Services.AddScoped<IMessageBus>(sp => sp.GetRequiredService<NServiceBusMessageBus>());

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructure(builder.Configuration);

var host = builder.Build();
host.Run();
