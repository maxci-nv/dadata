using Microsoft.Extensions.Options;
using NServiceBus;
using PL.Dadata.App.Messaging;
using PL.Dadata.Domain.Abstractions;
using PL.Dadata.Domain.Options;
using PL.Dadata.Infrastructure;
using PL.Dadata.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IValidateOptions<RabbitMqOptions>, RabbitMqOptionsValidator>();

var rabbitSection = builder.Configuration.GetSection(RabbitMqOptions.SectionName);
builder.Services
    .AddOptions<RabbitMqOptions>()
    .Bind(rabbitSection)
    .ValidateOnStart();

builder.Host.UseNServiceBus(context => NServiceBusEndpointFactory.Create(context.Configuration));

builder.Services.AddScoped<NServiceBusMessageBus>();
builder.Services.AddScoped<IMessageBus>(sp => sp.GetRequiredService<NServiceBusMessageBus>());
builder.Services.AddScoped<IMessageBusBinder>(sp => sp.GetRequiredService<NServiceBusMessageBus>());

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();

public partial class Program { }
