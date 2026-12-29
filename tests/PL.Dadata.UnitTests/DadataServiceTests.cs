using Microsoft.Extensions.Logging.Abstractions;
using PL.Dadata.Domain.Abstractions;
using PL.Dadata.Domain.Models;
using PL.Dadata.Services;
using PL.Dadata.Services.Abstractions;
using PL.Dadata.Contracts.Messages;

namespace PL.Dadata.UnitTests;

public sealed class DadataServiceTests
{
    [Fact]
    public async Task ProcessOrganizationByInnAsync_WhenFound_RepliesWithFetchedResponse()
    {
        var client = new FakeDadataClient
        {
            Organization = new Organization
            {
                Inn = "7707083893",
                Kpp = "773601001",
                Ogrn = "1027700132195",
                Name = "ПАО СБЕРБАНК",
                FullName = "ПУБЛИЧНОЕ АКЦИОНЕРНОЕ ОБЩЕСТВО \"СБЕРБАНК РОССИИ\"",
                Address = "г Москва",
                Status = "ACTIVE"
            }
        };
        var bus = new FakeMessageBus();
        var service = new DadataService(client, bus, NullLogger<DadataService>.Instance);

        await service.ProcessOrganizationByInnAsync(" 7707083893 ", " 773601001 ");

        var response = Assert.IsType<OrganizationFetchedResponse>(bus.Replies.Single());
        Assert.True(response.Found);
        Assert.Equal("7707083893", response.Inn);
        Assert.Equal("773601001", response.Kpp);
        Assert.Equal("ПАО СБЕРБАНК", response.Name);
        Assert.Equal("7707083893", client.LastInn);
        Assert.Equal("773601001", client.LastKpp);
    }

    [Fact]
    public async Task ProcessOrganizationByInnAsync_WhenNotFound_RepliesWithNotFoundResponse()
    {
        var client = new FakeDadataClient { Organization = null };
        var bus = new FakeMessageBus();
        var service = new DadataService(client, bus, NullLogger<DadataService>.Instance);

        await service.ProcessOrganizationByInnAsync("7707083893");

        var response = Assert.IsType<OrganizationNotFoundResponse>(bus.Replies.Single());
        Assert.Equal("7707083893", response.Inn);
        Assert.Equal("Организация не найдена.", response.Reason);
    }

    [Fact]
    public async Task ProcessOrganizationByInnAsync_WhenInnEmpty_Throws()
    {
        var service = new DadataService(new FakeDadataClient(), new FakeMessageBus(), NullLogger<DadataService>.Instance);

        await Assert.ThrowsAsync<ArgumentException>(() => service.ProcessOrganizationByInnAsync(" "));
    }

    [Fact]
    public async Task ProcessBankByBicAsync_WhenFound_RepliesWithFetchedResponse()
    {
        var client = new FakeDadataClient
        {
            Bank = new Bank
            {
                Bic = "044525225",
                Name = "ПАО Сбербанк",
                CorrespondentAccount = "30101810400000000225",
                Address = "г Москва",
                Status = "ACTIVE"
            }
        };
        var bus = new FakeMessageBus();
        var service = new DadataService(client, bus, NullLogger<DadataService>.Instance);

        await service.ProcessBankByBicAsync("044525225");

        var response = Assert.IsType<BankFetchedResponse>(bus.Replies.Single());
        Assert.True(response.Found);
        Assert.Equal("044525225", response.Bic);
        Assert.Equal("ПАО Сбербанк", response.Name);
    }

    [Fact]
    public async Task ProcessBankByBicAsync_WhenNotFound_RepliesWithNotFoundResponse()
    {
        var bus = new FakeMessageBus();
        var service = new DadataService(new FakeDadataClient { Bank = null }, bus, NullLogger<DadataService>.Instance);

        await service.ProcessBankByBicAsync("000000000");

        var response = Assert.IsType<BankNotFoundResponse>(bus.Replies.Single());
        Assert.Equal("000000000", response.Bic);
    }

    [Fact]
    public async Task ProcessBankByBicAsync_WhenBicEmpty_Throws()
    {
        var service = new DadataService(new FakeDadataClient(), new FakeMessageBus(), NullLogger<DadataService>.Instance);

        await Assert.ThrowsAsync<ArgumentException>(() => service.ProcessBankByBicAsync(""));
    }

    [Fact]
    public async Task ProcessBalanceAsync_WhenFound_RepliesWithFetchedResponse()
    {
        var client = new FakeDadataClient
        {
            Balance = new Balance
            {
                AccountId = "acc-1",
                Amount = 123.45m,
                Currency = "RUB",
                AsOf = new DateTimeOffset(2026, 12, 29, 0, 0, 0, TimeSpan.Zero)
            }
        };
        var bus = new FakeMessageBus();
        var service = new DadataService(client, bus, NullLogger<DadataService>.Instance);

        await service.ProcessBalanceAsync("acc-1");

        var response = Assert.IsType<BalanceFetchedResponse>(bus.Replies.Single());
        Assert.True(response.Found);
        Assert.Equal(123.45m, response.Amount);
        Assert.Equal("RUB", response.Currency);
    }

    [Fact]
    public async Task ProcessBalanceAsync_WhenNotFound_RepliesWithNotFoundResponse()
    {
        var bus = new FakeMessageBus();
        var service = new DadataService(new FakeDadataClient { Balance = null }, bus, NullLogger<DadataService>.Instance);

        await service.ProcessBalanceAsync("acc-404");

        var response = Assert.IsType<BalanceNotFoundResponse>(bus.Replies.Single());
        Assert.Equal("acc-404", response.AccountId);
    }

    [Fact]
    public async Task ProcessBalanceAsync_WhenAccountIdEmpty_Throws()
    {
        var service = new DadataService(new FakeDadataClient(), new FakeMessageBus(), NullLogger<DadataService>.Instance);

        await Assert.ThrowsAsync<ArgumentException>(() => service.ProcessBalanceAsync("   "));
    }

    private sealed class FakeDadataClient : IDadataClient
    {
        public Organization? Organization { get; set; }
        public Bank? Bank { get; set; }
        public Balance? Balance { get; set; }
        public string? LastInn { get; private set; }
        public string? LastKpp { get; private set; }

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

    private sealed class FakeMessageBus : IMessageBus
    {
        public List<object> Replies { get; } = new();
        public List<object> Sent { get; } = new();
        public List<object> Published { get; } = new();

        public Task ReplyAsync<T>(T message, CancellationToken cancellationToken = default)
        {
            Replies.Add(message!);
            return Task.CompletedTask;
        }

        public Task SendAsync<T>(T message, CancellationToken cancellationToken = default)
        {
            Sent.Add(message!);
            return Task.CompletedTask;
        }

        public Task PublishAsync<T>(T message, CancellationToken cancellationToken = default)
        {
            Published.Add(message!);
            return Task.CompletedTask;
        }
    }
}
