using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using PL.Dadata.Domain.Abstractions;
using PL.Dadata.Domain.Models;
using PL.Dadata.Domain.Options;
using PL.Dadata.Infrastructure.Dadata.Models;

namespace PL.Dadata.Infrastructure.Dadata;

public sealed class DadataClient : IDadataClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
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
        return DadataMapper.MapOrganization(inn, payload?.Suggestions?.FirstOrDefault());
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
        return DadataMapper.MapBank(bic, payload?.Suggestions?.FirstOrDefault());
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
        return DadataMapper.MapBalance(accountId, payload);
    }
}
