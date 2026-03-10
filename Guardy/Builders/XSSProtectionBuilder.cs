using Guardy.Builders.Base;
using Guardy.Constants;
using Guardy.Constants.Directives;
using Guardy.Models;

namespace Guardy.Builders;

public class XSSProtectionBuilder : SecurityHeaderBuilder
{
    private SecurityHeaderModel _securityHeader = new SecurityHeaderModel(SecurityHeaderNames.XXssProtection);
    private bool _enabled;
    private bool _modeBlock;

    public XSSProtectionBuilder Disable()
    {
        _enabled = false;
        _modeBlock = false;
        _securityHeader.HeaderValue = XSSProtectionDirectives.Disable;
        return this;
    }

    public XSSProtectionBuilder Enable()
    {
        _enabled = true;
        return this;
    }

    public XSSProtectionBuilder SetModeBlock()
    {
        _enabled = true;
        _modeBlock = true;
        return this;
    }

    public override SecurityHeaderModel Build()
    {
        if (!_enabled && string.IsNullOrEmpty(_securityHeader.HeaderValue))
        {
            throw new InvalidOperationException("X-XSS-Protection directive must be set. Use Enable(), Disable(), or SetModeBlock().");
        }

        if (_enabled)
        {
            _securityHeader.HeaderValue = XSSProtectionDirectives.Enable;

            if (_modeBlock)
            {
                _securityHeader.HeaderValue += $"; {XSSProtectionDirectives.ModeBlock}";
            }
        }

        return _securityHeader;
    }
}