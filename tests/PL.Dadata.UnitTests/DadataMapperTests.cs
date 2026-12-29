using PL.Dadata.Infrastructure.Dadata;
using PL.Dadata.Infrastructure.Dadata.Models;

namespace PL.Dadata.UnitTests;

public sealed class DadataMapperTests
{
    [Fact]
    public void MapOrganization_WhenSuggestionIsNull_ReturnsNull()
    {
        var result = DadataMapper.MapOrganization("7707083893", null);

        Assert.Null(result);
    }

    [Fact]
    public void MapOrganization_WhenDataPresent_MapsFields()
    {
        var suggestion = new PartySuggestion
        {
            Value = "ПАО СБЕРБАНК",
            Data = new PartyData
            {
                Inn = "7707083893",
                Kpp = "773601001",
                Ogrn = "1027700132195",
                Name = new PartyName
                {
                    FullWithOpf = "ПУБЛИЧНОЕ АКЦИОНЕРНОЕ ОБЩЕСТВО \"СБЕРБАНК РОССИИ\"",
                    ShortWithOpf = "ПАО СБЕРБАНК"
                },
                Address = new PartyAddress { Value = "г Москва, ул Вавилова, д 19" },
                State = new PartyState { Status = "ACTIVE" },
                Documents = new PartyDocuments
                {
                    FtsRegistration = new PartyDocument
                    {
                        Type = "FTS_REGISTRATION",
                        Series = "77",
                        Number = "123456",
                        IssueDate = new DateTimeOffset(2002, 8, 16, 0, 0, 0, TimeSpan.Zero),
                        IssueAuthority = "7700"
                    },
                    Smb = new PartySmb
                    {
                        Type = "SMB",
                        Category = "MEDIUM",
                        IssueDate = new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero)
                    }
                }
            }
        };

        var result = DadataMapper.MapOrganization("fallback-inn", suggestion);

        Assert.NotNull(result);
        Assert.Equal("7707083893", result.Inn);
        Assert.Equal("773601001", result.Kpp);
        Assert.Equal("1027700132195", result.Ogrn);
        Assert.Equal("ПАО СБЕРБАНК", result.Name);
        Assert.Equal("ПУБЛИЧНОЕ АКЦИОНЕРНОЕ ОБЩЕСТВО \"СБЕРБАНК РОССИИ\"", result.FullName);
        Assert.Equal("г Москва, ул Вавилова, д 19", result.Address);
        Assert.Equal("ACTIVE", result.Status);
        Assert.NotNull(result.Documents);
        Assert.Equal("77", result.Documents!.FtsRegistration!.Series);
        Assert.Equal("MEDIUM", result.Documents.Smb!.Category);
    }

    [Fact]
    public void MapBank_WhenDataPresent_MapsFields()
    {
        var suggestion = new BankSuggestion
        {
            Value = "ПАО Сбербанк",
            Data = new BankData
            {
                Bic = "044525225",
                Swift = "SABRRUMM",
                Inn = "7707083893",
                Kpp = "773601001",
                CorrespondentAccount = "30101810400000000225",
                RegistrationNumber = "1481",
                Name = new BankName { Payment = "Сбербанк России" },
                Address = new BankAddress { Value = "г Москва" },
                State = new BankState { Status = "ACTIVE" }
            }
        };

        var result = DadataMapper.MapBank("fallback-bic", suggestion);

        Assert.NotNull(result);
        Assert.Equal("044525225", result.Bic);
        Assert.Equal("SABRRUMM", result.Swift);
        Assert.Equal("Сбербанк России", result.PaymentName);
        Assert.Equal("30101810400000000225", result.CorrespondentAccount);
        Assert.Equal("ACTIVE", result.Status);
    }

    [Fact]
    public void MapBalance_WhenPayloadMissingAccount_UsesFallbackAndDefaultsCurrency()
    {
        var payload = new BalanceResponse
        {
            Amount = 10m,
            Currency = null,
            AsOf = null
        };

        var result = DadataMapper.MapBalance("acc-1", payload);

        Assert.NotNull(result);
        Assert.Equal("acc-1", result.AccountId);
        Assert.Equal(10m, result.Amount);
        Assert.Equal("RUB", result.Currency);
        Assert.NotEqual(default, result.AsOf);
    }

    [Fact]
    public void MapBalance_WhenPayloadIsNull_ReturnsNull()
    {
        var result = DadataMapper.MapBalance("acc-1", null);

        Assert.Null(result);
    }
}
