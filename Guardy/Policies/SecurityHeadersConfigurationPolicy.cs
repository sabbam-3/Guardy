using Guardy.Configurations;
using Guardy.Constants;
using Guardy.Models;
using Microsoft.Extensions.Options;

namespace Guardy.Policies;

public class SecurityHeadersConfigurationPolicy(IOptions<SecurityHeadersConfiguration> options)
{
    public List<SecurityHeaderModel> Headers { get; private set; } = new List<SecurityHeaderModel>();

    public SecurityHeadersConfigurationPolicy AddContentSecurityPolicy()
    {
        var contentSecurityPolicy = options.Value.ContentSecurityPolicy;

        if(contentSecurityPolicy is null)
        {
            throw new ArgumentNullException(
                nameof(options.Value.ContentSecurityPolicy),
                $"{SecurityHeaderNames.ContentSecurityPolicy} header value cannot be null.");
        }

        var securityHeader = new SecurityHeaderModel(
            SecurityHeaderNames.ContentSecurityPolicy,
            contentSecurityPolicy);

        Headers.Add(securityHeader);

        return this;
    }

    public SecurityHeadersConfigurationPolicy AddReferrerPolicy()
    {
        var referrerPolicy = options.Value.ReferrerPolicy;

        if (referrerPolicy is null)
        {
            throw new ArgumentNullException(
                nameof(options.Value.ReferrerPolicy),
                $"{SecurityHeaderNames.ReferrerPolicy} header value cannot be null.");
        }

        var securityHeader = new SecurityHeaderModel(
            SecurityHeaderNames.ReferrerPolicy,
            referrerPolicy);

        Headers.Add(securityHeader);

        return this;
    }

    public SecurityHeadersConfigurationPolicy AddStrictTransportSecurity()
    {
        var strictTransportSecurity = options.Value.StrictTransportSecurity;

        if (strictTransportSecurity is null)
        {
            throw new ArgumentNullException(
                nameof(options.Value.StrictTransportSecurity),
                $"{SecurityHeaderNames.StrictTransportSecurity} header value cannot be null.");
        }

        var securityHeader = new SecurityHeaderModel(
            SecurityHeaderNames.StrictTransportSecurity,
            strictTransportSecurity);

        Headers.Add(securityHeader);

        return this;
    }

    public SecurityHeadersConfigurationPolicy AddXContentTypeOptions()
    {
        var xContentTypeOptions = options.Value.XContentTypeOptions;

        if (xContentTypeOptions is null)
        {
            throw new ArgumentNullException(
                nameof(options.Value.XContentTypeOptions),
                $"{SecurityHeaderNames.XContentTypeOptions} header value cannot be null.");
        }

        var securityHeader = new SecurityHeaderModel(
            SecurityHeaderNames.XContentTypeOptions,
            xContentTypeOptions);

        Headers.Add(securityHeader);

        return this;
    }

    public SecurityHeadersConfigurationPolicy AddXFrameOptions()
    {
        var xFrameOptions = options.Value.XFrameOptions;

        if (xFrameOptions is null)
        {
            throw new ArgumentNullException(
                nameof(options.Value.XFrameOptions),
                $"{SecurityHeaderNames.XFrameOptions} header value cannot be null.");
        }

        var securityHeader = new SecurityHeaderModel(
            SecurityHeaderNames.XFrameOptions,
            xFrameOptions);

        Headers.Add(securityHeader);

        return this;
    }

    public SecurityHeadersConfigurationPolicy AddXSSProtection()
    {
        var xssProtection = options.Value.XSSProtection;

        if (xssProtection is null)
        {
            throw new ArgumentNullException(
                nameof(options.Value.XSSProtection),
                $"{SecurityHeaderNames.XXssProtection} header value cannot be null.");
        }

        var securityHeader = new SecurityHeaderModel(
            SecurityHeaderNames.XXssProtection,
            xssProtection);

        Headers.Add(securityHeader);

        return this;
    }
}