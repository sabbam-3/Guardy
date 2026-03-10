using Guardy.Middlewares;
using Guardy.Policies;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Guardy.Extensions;

public static class SecurityHeadersMiddlewareExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<SecurityHeadersMiddleware>();
    }

    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder builder, Action<SecurityHeadersPolicyBuilder> securityHeaders)
    {
        SecurityHeadersPolicyBuilder securityHeader = new SecurityHeadersPolicyBuilder();

        securityHeaders(securityHeader);

        return builder.UseMiddleware<SecurityHeadersMiddleware>(securityHeader);
    }

    public static IApplicationBuilder UseSecurityHeadersFromConfiguration(this IApplicationBuilder builder, Action<SecurityHeadersConfigurationPolicy> securityHeaders)
    {
        var securityHeadersService = builder.ApplicationServices.GetRequiredService<SecurityHeadersConfigurationPolicy>();

        securityHeaders(securityHeadersService);

        return builder.UseMiddleware<SecurityHeadersConfigurationMiddleware>(securityHeadersService);
    }
}