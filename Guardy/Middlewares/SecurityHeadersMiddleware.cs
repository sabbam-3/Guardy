using Guardy.Policies;
using Microsoft.AspNetCore.Http;

namespace Guardy.Middlewares;

public class SecurityHeadersMiddleware(
    RequestDelegate next,
    SecurityHeadersPolicyBuilder policyBuilder)
{
    public async Task InvokeAsync(HttpContext context)
    {
        foreach (var header in policyBuilder.Headers)
        {
            var headerModel = header.Build();

            context.Response.Headers.Append(headerModel.HeaderName, headerModel.HeaderValue);
        }

        await next(context);
    }
}