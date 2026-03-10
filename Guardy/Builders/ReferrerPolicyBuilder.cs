using Guardy.Builders.Base;
using Guardy.Constants;
using Guardy.Constants.Directives;
using Guardy.Models;

namespace Guardy.Builders;

public class ReferrerPolicyBuilder : SecurityHeaderBuilder
{
    private SecurityHeaderModel _securityHeader = new SecurityHeaderModel(SecurityHeaderNames.ReferrerPolicy);

    public ReferrerPolicyBuilder SetNoReferrer()
    {
        AddPolicy(ReferrerPolicyDirectives.NoReferrer);
        return this;
    }

    public ReferrerPolicyBuilder SetNoReferrerWhenDowngrade()
    {
        AddPolicy(ReferrerPolicyDirectives.NoReferrerWhenDowngrade);
        return this;
    }

    public ReferrerPolicyBuilder SetOrigin()
    {
        AddPolicy(ReferrerPolicyDirectives.Origin);
        return this;
    }

    public ReferrerPolicyBuilder SetOriginWhenCrossOrigin()
    {
        AddPolicy(ReferrerPolicyDirectives.OriginWhenCrossOrigin);
        return this;
    }

    public ReferrerPolicyBuilder SetSameOrigin()
    {
        AddPolicy(ReferrerPolicyDirectives.SameOrigin);
        return this;
    }

    public ReferrerPolicyBuilder SetStrictOrigin()
    {
        AddPolicy(ReferrerPolicyDirectives.StrictOrigin);
        return this;
    }

    public ReferrerPolicyBuilder SetStrictOriginWhenCrossOrigin()
    {
        AddPolicy(ReferrerPolicyDirectives.StrictOriginWhenCrossOrigin);
        return this;
    }

    public ReferrerPolicyBuilder SetUnsafeUrl()
    {
        AddPolicy(ReferrerPolicyDirectives.UnsafeUrl);
        return this;
    }

    private void AddPolicy(string policy)
    {
        if (string.IsNullOrEmpty(_securityHeader.HeaderValue))
        {
            _securityHeader.HeaderValue = policy;
        }
        else
        {
            _securityHeader.HeaderValue += $", {policy}";
        }
    }

    public override SecurityHeaderModel Build()
    {
        _securityHeader.HeaderValue = _securityHeader.HeaderValue?.Trim() ?? string.Empty;
        return _securityHeader;
    }
}