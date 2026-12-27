using PL.Dadata.App.Messaging;
using PL.Dadata.App.Messaging.Handlers;
using PL.Dadata.Contracts.Commands;
using PL.Dadata.Infrastructure;
using PL.Dadata.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection(RabbitMqOptions.SectionName));

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IMessageHandler<GetOrganizationByInnCommand>, GetOrganizationByInnHandler>();
builder.Services.AddScoped<IMessageHandler<GetBankByBicCommand>, GetBankByBicHandler>();
builder.Services.AddScoped<IMessageHandler<GetBalanceCommand>, GetBalanceHandler>();

builder.Services.AddHostedService<RabbitMqConsumerHostedService>();

var host = builder.Build();
host.Run();
