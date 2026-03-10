using Guardy.Builders.Base;
using Guardy.Constants;
using Guardy.Constants.Directives;
using Guardy.Models;

namespace Guardy.Builders;

public class StrictTransportSecurityBuilder : SecurityHeaderBuilder
{
    private SecurityHeaderModel _securityHeader = new SecurityHeaderModel(SecurityHeaderNames.StrictTransportSecurity);
    private int? _maxAge;
    private bool _includeSubDomains;
    private bool _preload;

    public StrictTransportSecurityBuilder SetMaxAge(int seconds)
    {
        _maxAge = seconds;
        return this;
    }

    public StrictTransportSecurityBuilder SetMaxAgeInDays(int days)
    {
        _maxAge = days * 86400;
        return this;
    }

    public StrictTransportSecurityBuilder SetMaxAgeInYears(int years)
    {
        _maxAge = years * 31536000;
        return this;
    }

    public StrictTransportSecurityBuilder IncludeSubDomains()
    {
        _includeSubDomains = true;
        return this;
    }

    public StrictTransportSecurityBuilder EnablePreload()
    {
        _preload = true;
        return this;
    }

    public override SecurityHeaderModel Build()
    {
        if (!_maxAge.HasValue)
        {
            throw new InvalidOperationException("max-age directive is required for Strict-Transport-Security header.");
        }

        var headerValue = $"{StrictTransportSecurityDirectives.MaxAge}={_maxAge.Value}";

        if (_includeSubDomains)
        {
            headerValue += $"; {StrictTransportSecurityDirectives.IncludeSubDomains}";
        }

        if (_preload)
        {
            headerValue += $"; {StrictTransportSecurityDirectives.Preload}";
        }

        _securityHeader.HeaderValue = headerValue;
        return _securityHeader;
    }
}