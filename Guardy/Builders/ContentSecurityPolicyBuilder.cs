using Guardy.Builders.Base;
using Guardy.Constants;
using Guardy.Constants.Directives;
using Guardy.Models;

namespace Guardy.Builders;

public class ContentSecurityPolicyBuilder : SecurityHeaderBuilder
{
    private SecurityHeaderModel _securityHeader = new SecurityHeaderModel(SecurityHeaderNames.ContentSecurityPolicy);

    public ContentSecurityPolicyBuilder AddDefaultSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.DefaultSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddScriptSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.ScriptSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddStyleSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.StyleSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddImgSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.ImgSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddFontSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.FontSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddConnectSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.ConnectSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddMediaSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.MediaSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddObjectSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.ObjectSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddFrameSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.FrameSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddChildSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.ChildSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddWorkerSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.WorkerSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddManifestSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.ManifestSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddPrefetchSrc(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.PrefetchSrc} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddFrameAncestors(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.FrameAncestors} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddFormAction(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.FormAction} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddBaseUri(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.BaseUri} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddNavigateTo(params string[] sources)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.NavigateTo} {string.Join(" ", sources)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddSandbox(params string[] values)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.Sandbox} {string.Join(" ", values)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddReportUri(params string[] uris)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.ReportUri} {string.Join(" ", uris)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddReportTo(string groupName)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.ReportTo} {groupName}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddPluginTypes(params string[] mimeTypes)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.PluginTypes} {string.Join(" ", mimeTypes)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddRequireTrustedTypesFor(params string[] values)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.RequireTrustedTypesFor} {string.Join(" ", values)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddTrustedTypes(params string[] policyNames)
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.TrustedTypes} {string.Join(" ", policyNames)}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddUpgradeInsecureRequests()
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.UpgradeInsecureRequests}; ";
        return this;
    }

    public ContentSecurityPolicyBuilder AddBlockAllMixedContent()
    {
        _securityHeader.HeaderValue += $"{ContentSecurityPolicyDirectives.BlockAllMixedContent}; ";
        return this;
    }

    public override SecurityHeaderModel Build()
    {
        _securityHeader.HeaderValue = _securityHeader.HeaderValue.Trim();
        return _securityHeader;
    }
}