using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using PL.Dadata.Domain.Abstractions;
using PL.Dadata.Domain.Models;
using PL.Dadata.Infrastructure.Dadata.Models;

namespace PL.Dadata.Infrastructure.Dadata;

public sealed class DadataClient : IDadataClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly DadataOptions _options;

    public DadataClient(HttpClient httpClient, IOptions<DadataOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<Organization?> FindOrganizationByInnAsync(string inn, string? kpp = null, CancellationToken cancellationToken = default)
    {
        var request = new Dictionary<string, object?>
        {
            ["query"] = inn,
            ["kpp"] = kpp
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/suggestions/api/4_1/rs/findById/party",
            request,
            JsonOptions,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<DadataResponse<PartySuggestion>>(JsonOptions, cancellationToken);
        var suggestion = payload?.Suggestions?.FirstOrDefault();
        if (suggestion?.Data is null)
        {
            return null;
        }

        return new Organization
        {
            Inn = suggestion.Data.Inn ?? inn,
            Kpp = suggestion.Data.Kpp,
            Ogrn = suggestion.Data.Ogrn,
            Name = suggestion.Value ?? suggestion.Data.Name?.ShortWithOpf ?? string.Empty,
            FullName = suggestion.Data.Name?.FullWithOpf,
            Address = suggestion.Data.Address?.Value,
            Status = suggestion.Data.State?.Status
        };
    }

    public async Task<Bank?> FindBankByBicAsync(string bic, CancellationToken cancellationToken = default)
    {
        var request = new Dictionary<string, object?> { ["query"] = bic };

        using var response = await _httpClient.PostAsJsonAsync(
            "/suggestions/api/4_1/rs/findById/bank",
            request,
            JsonOptions,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<DadataResponse<BankSuggestion>>(JsonOptions, cancellationToken);
        var suggestion = payload?.Suggestions?.FirstOrDefault();
        if (suggestion?.Data is null)
        {
            return null;
        }

        return new Bank
        {
            Bic = suggestion.Data.Bic ?? bic,
            Swift = suggestion.Data.Swift,
            Inn = suggestion.Data.Inn,
            Kpp = suggestion.Data.Kpp,
            Name = suggestion.Value ?? suggestion.Data.Name?.Payment ?? string.Empty,
            PaymentName = suggestion.Data.Name?.Payment,
            CorrespondentAccount = suggestion.Data.CorrespondentAccount,
            RegistrationNumber = suggestion.Data.RegistrationNumber,
            Address = suggestion.Data.Address?.Value,
            Status = suggestion.Data.State?.Status
        };
    }

    public async Task<Balance?> GetBalanceAsync(string accountId, CancellationToken cancellationToken = default)
    {
        // Эндпоинт баланса настраивается через DadataOptions.BalanceEndpoint.
        var endpoint = string.IsNullOrWhiteSpace(_options.BalanceEndpoint)
            ? "/profile/balance"
            : _options.BalanceEndpoint;

        using var response = await _httpClient.GetAsync($"{endpoint}?accountId={Uri.EscapeDataString(accountId)}", cancellationToken);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<BalanceResponse>(JsonOptions, cancellationToken);
        if (payload is null)
        {
            return null;
        }

        return new Balance
        {
            AccountId = string.IsNullOrWhiteSpace(payload.AccountId) ? accountId : payload.AccountId,
            Amount = payload.Amount,
            Currency = string.IsNullOrWhiteSpace(payload.Currency) ? "RUB" : payload.Currency,
            AsOf = payload.AsOf ?? DateTimeOffset.UtcNow
        };
    }
}
