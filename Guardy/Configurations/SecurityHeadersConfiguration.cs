namespace Guardy.Configurations;

public class SecurityHeadersConfiguration
{
    public const string SectionName = "SecurityHeaders";

    public string? ContentSecurityPolicy { get; init; }
    public string? ReferrerPolicy { get; init; }
    public string? StrictTransportSecurity { get; init; }
    public string? XContentTypeOptions { get; init; }
    public string? XFrameOptions { get; init; }
    public string? XSSProtection { get; init; }
}
