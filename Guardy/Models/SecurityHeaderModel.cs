namespace Guardy.Models;

public class SecurityHeaderModel
{
    public string HeaderName { get; set; }

    public string HeaderValue { get; set; }

    public SecurityHeaderModel(string securityHeaderName, string? securityHeaderValue = null)
    {
        HeaderName = securityHeaderName;
        HeaderValue = securityHeaderValue ?? string.Empty;
    }
}