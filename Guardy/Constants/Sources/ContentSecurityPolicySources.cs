namespace Guardy.Constants.Sources;

public static class ContentSecurityPolicySources
{
    public const string Self = "'self'";
    public const string None = "'none'";
    public const string UnsafeInline = "'unsafe-inline'";
    public const string UnsafeEval = "'unsafe-eval'";
    public const string UnsafeHashes = "'unsafe-hashes'";
    public const string StrictDynamic = "'strict-dynamic'";
    public const string ReportSample = "'report-sample'";
    public const string WasmUnsafeEval = "'wasm-unsafe-eval'";
    public const string Blob = "blob:";
    public const string Data = "data:";
    public const string Mediastream = "mediastream:";
    public const string Filesystem = "filesystem:";
    public const string Https = "https:";
    public const string Http = "http:";
    public const string Ws = "ws:";
    public const string Wss = "wss:";
    public const string Wildcard = "*";
}