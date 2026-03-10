using Guardy.Policies;
using Microsoft.AspNetCore.Http;

namespace Guardy.Middlewares;

public class SecurityHeadersConfigurationMiddleware(
    RequestDelegate next,
    SecurityHeadersConfigurationPolicy configurationPolicy)
{
    public async Task InvokeAsync(HttpContext context)
    {
        foreach(var securityHeader in configurationPolicy.Headers)
        {
            context.Response.Headers.Append(securityHeader.HeaderName, securityHeader.HeaderValue);
        }

        await next(context);
    }
}