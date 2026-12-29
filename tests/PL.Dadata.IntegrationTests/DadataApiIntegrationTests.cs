using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PL.Dadata.App.Messaging;
using PL.Dadata.Contracts.Messages;
using PL.Dadata.Domain.Abstractions;
using PL.Dadata.Domain.Models;

namespace PL.Dadata.IntegrationTests;

public sealed class DadataApiIntegrationTests : IClassFixture<DadataApiFactory>
{
    private readonly DadataApiFactory _factory;

    public DadataApiIntegrationTests(DadataApiFactory factory)
    {
        _factory = factory;
        _factory.Reset();
    }

    [Fact]
    public async Task OrganizationRequest_ViaTestApi_IsHandledByBusinessLogic_WithMockedDependencies()
    {
        _factory.FakeDadataClient.Organization = new Organization
        {
            Inn = "7707083893",
            Kpp = "773601001",
            Ogrn = "1027700132195",
            Name = "ПАО СБЕРБАНК",
            FullName = "ПУБЛИЧНОЕ АКЦИОНЕРНОЕ ОБЩЕСТВО \"СБЕРБАНК РОССИИ\"",
            Address = "г Москва",
            Status = "ACTIVE"
        };

        var client = _factory.CreateClient();

        var response = await client.PostAsync("/api/test/organization?inn=7707083893&kpp=773601001", content: null);

        Assert.Equal(System.Net.HttpStatusCode.Accepted, response.StatusCode);

        var reply = await _factory.Bus.WaitForReplyAsync<OrganizationFetchedResponse>(TimeSpan.FromSeconds(150));

        Assert.True(reply.Found);
        Assert.Equal("7707083893", reply.Inn);
        Assert.Equal("773601001", reply.Kpp);
        Assert.Equal("ПАО СБЕРБАНК", reply.Name);
        Assert.Equal("7707083893", _factory.FakeDadataClient.LastInn);
    }

    [Fact]
    public async Task OrganizationRequest_WhenNotFound_BusinessLogicRepliesWithNotFoundMessage()
    {
        _factory.FakeDadataClient.Organization = null;

        var client = _factory.CreateClient();

        var response = await client.PostAsync("/api/test/organization?inn=0000000000", content: null);

        Assert.Equal(System.Net.HttpStatusCode.Accepted, response.StatusCode);

        var reply = await _factory.Bus.WaitForReplyAsync<OrganizationNotFoundResponse>(TimeSpan.FromSeconds(15));

        Assert.Equal("0000000000", reply.Inn);
        Assert.Equal("Организация не найдена.", reply.Reason);
    }
}

public sealed class DadataApiFactory : WebApplicationFactory<Program>
{
    public FakeDadataClient FakeDadataClient { get; } = new();
    public CapturingMessageBus Bus { get; } = new();

    private readonly string _storageDirectory = Path.Combine(Path.GetTempPath(), "pl-dadata-tests", Guid.NewGuid().ToString("N"));

    public DadataApiFactory()
    {
        // Транспорт подменяется в фабрике тестов (без if в продуктовом коде).
        NServiceBusEndpointFactory.CreateEndpoint = config =>
        {
            var testConfig = new ConfigurationBuilder()
                .AddConfiguration(config)
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["NServiceBus:LearningTransportStorageDirectory"] = _storageDirectory
                })
                .Build();

            return NServiceBusEndpointFactory.CreateLearning(testConfig);
        };
    }

    public void Reset()
    {
        FakeDadataClient.Reset();
        Bus.Reset();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Dadata:BaseUrl"] = "https://suggestions.dadata.ru",
                ["Dadata:Token"] = "test-token"
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDadataClient>();
            services.AddSingleton<IDadataClient>(FakeDadataClient);

            services.RemoveAll<IMessageBus>();
            services.RemoveAll<IMessageBusBinder>();
            services.AddScoped<IMessageBus>(_ => Bus);
            services.AddScoped<IMessageBusBinder>(_ => Bus);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            NServiceBusEndpointFactory.CreateEndpoint = NServiceBusEndpointFactory.CreateRabbitMq;

            if (Directory.Exists(_storageDirectory))
            {
                try
                {
                    Directory.Delete(_storageDirectory, recursive: true);
                }
                catch
                {
                    // best-effort cleanup
                }
            }
        }
    }
}

public sealed class FakeDadataClient : IDadataClient
{
    public Organization? Organization { get; set; }
    public Bank? Bank { get; set; }
    public Balance? Balance { get; set; }
    public string? LastInn { get; private set; }
    public string? LastKpp { get; private set; }

    public void Reset()
    {
        Organization = null;
        Bank = null;
        Balance = null;
        LastInn = null;
        LastKpp = null;
    }

    public Task<Organization?> FindOrganizationByInnAsync(string inn, string? kpp = null, CancellationToken cancellationToken = default)
    {
        LastInn = inn;
        LastKpp = kpp;
        return Task.FromResult(Organization);
    }

    public Task<Bank?> FindBankByBicAsync(string bic, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Bank);
    }

    public Task<Balance?> GetBalanceAsync(string accountId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Balance);
    }
}

public sealed class CapturingMessageBus : IMessageBus, IMessageBusBinder
{
    private readonly object _sync = new();
    private readonly List<object> _replies = new();

    public void Reset()
    {
        lock (_sync)
        {
            _replies.Clear();
        }
    }

    public void Bind(object context)
    {
        // В интеграционном тесте reply перехватывается тестовой шиной/шпионом.
    }

    public Task ReplyAsync<T>(T message, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            _replies.Add(message!);
        }

        return Task.CompletedTask;
    }

    public Task SendAsync<T>(T message, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) => Task.CompletedTask;

    public async Task<T> WaitForReplyAsync<T>(TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow.Add(timeout);

        while (DateTime.UtcNow < deadline)
        {
            lock (_sync)
            {
                var match = _replies.OfType<T>().FirstOrDefault();
                if (match is not null)
                {
                    return match;
                }
            }

            await Task.Delay(100);
        }

        throw new TimeoutException($"Сообщение типа {typeof(T).Name} не было получено за {timeout.TotalSeconds} сек.");
    }
}
