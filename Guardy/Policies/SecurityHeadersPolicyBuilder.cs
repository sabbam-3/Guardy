using Guardy.Builders;
using Guardy.Builders.Base;

namespace Guardy.Policies;

public class SecurityHeadersPolicyBuilder
{
    public List<SecurityHeaderBuilder> Headers { get; private set; } = new List<SecurityHeaderBuilder>();

    public ContentSecurityPolicyBuilder AddContentSecurityPolicy()
    {
        var contentSecurityPolicy = new ContentSecurityPolicyBuilder();

        Headers.Add(contentSecurityPolicy);

        return contentSecurityPolicy;
    }

    public ReferrerPolicyBuilder AddReferrerPolicy()
    {
        var referrerPolicy = new ReferrerPolicyBuilder();
        Headers.Add(referrerPolicy);
        return referrerPolicy;
    }

    public StrictTransportSecurityBuilder AddStrictTransportSecurity()
    {
        var strictTransportSecurity = new StrictTransportSecurityBuilder();
        Headers.Add(strictTransportSecurity);
        return strictTransportSecurity;
    }

    public XContentTypeOptionBuilder AddXContentTypeOptions()
    {
        var xContentTypeOptions = new XContentTypeOptionBuilder();
        Headers.Add(xContentTypeOptions);
        return xContentTypeOptions;
    }

    public XFrameOptionBuilder AddXFrameOptions()
    {
        var xFrameOptions = new XFrameOptionBuilder();
        Headers.Add(xFrameOptions);
        return xFrameOptions;
    }

    public XSSProtectionBuilder AddXSSProtection()
    {
        var xssProtection = new XSSProtectionBuilder();
        Headers.Add(xssProtection);
        return xssProtection;
    }
}