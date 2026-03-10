using Guardy.Builders.Base;
using Guardy.Constants;
using Guardy.Constants.Directives;
using Guardy.Models;

namespace Guardy.Builders;

public class XFrameOptionBuilder : SecurityHeaderBuilder
{
    private SecurityHeaderModel _securityHeader = new SecurityHeaderModel(SecurityHeaderNames.XFrameOptions);

    public XFrameOptionBuilder SetDeny()
    {
        _securityHeader.HeaderValue = XFrameOptionDirectives.Deny;
        return this;
    }

    public XFrameOptionBuilder SetSameOrigin()
    {
        _securityHeader.HeaderValue = XFrameOptionDirectives.SameOrigin;
        return this;
    }

    public override SecurityHeaderModel Build()
    {
        if (string.IsNullOrEmpty(_securityHeader.HeaderValue))
        {
            throw new InvalidOperationException("X-Frame-Options directive must be set. Use SetDeny() or SetSameOrigin().");
        }

        return _securityHeader;
    }
}