using Microsoft.Extensions.DependencyInjection;
using PL.Dadata.Services.Abstractions;

namespace PL.Dadata.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IDadataService, DadataService>();
        return services;
    }
}
