using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PL.Dadata.Domain.Abstractions;
using PL.Dadata.Domain.Options;
using PL.Dadata.Infrastructure.Dadata;

namespace PL.Dadata.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DadataOptions>(configuration.GetSection(DadataOptions.SectionName));

        services.AddHttpClient<IDadataClient, DadataClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<DadataOptions>>().Value;

            client.BaseAddress = new Uri(options.BaseUrl);
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");

            if (!string.IsNullOrWhiteSpace(options.Token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Token", options.Token);
            }

            if (!string.IsNullOrWhiteSpace(options.Secret))
            {
                client.DefaultRequestHeaders.Remove("X-Secret");
                client.DefaultRequestHeaders.Add("X-Secret", options.Secret);
            }
        });

        return services;
    }
}
