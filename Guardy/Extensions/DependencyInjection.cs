using Guardy.Configurations;
using Guardy.Policies;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Guardy.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddGuardy(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<SecurityHeadersConfigurationPolicy>();

        services.Configure<SecurityHeadersConfiguration>(configuration.GetSection(SecurityHeadersConfiguration.SectionName));

        return services;
    }
}