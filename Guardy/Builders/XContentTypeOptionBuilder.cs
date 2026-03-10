using Guardy.Builders.Base;
using Guardy.Constants;
using Guardy.Constants.Directives;
using Guardy.Models;

namespace Guardy.Builders;

public class XContentTypeOptionBuilder : SecurityHeaderBuilder
{
    private SecurityHeaderModel _securityHeader = new SecurityHeaderModel(SecurityHeaderNames.XContentTypeOptions);

    public XContentTypeOptionBuilder SetNoSniff()
    {
        _securityHeader.HeaderValue = XContentTypeOptionDirectives.NoSniff;
        return this;
    }

    public override SecurityHeaderModel Build()
    {
        return _securityHeader;
    }
}