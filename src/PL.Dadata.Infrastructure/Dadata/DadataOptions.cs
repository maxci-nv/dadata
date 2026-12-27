namespace PL.Dadata.Infrastructure.Dadata;

public sealed class DadataOptions
{
    public const string SectionName = "Dadata";

    public string BaseUrl { get; set; } = "https://suggestions.dadata.ru";
    public string Token { get; set; } = string.Empty;
    public string? Secret { get; set; }

    /// <summary>
    /// Относительный путь для запроса текущего баланса.
    /// Вынесен в настройки, так как зависит от используемого продукта/контракта Dadata.
    /// </summary>
    public string BalanceEndpoint { get; set; } = "/profile/balance";
}
