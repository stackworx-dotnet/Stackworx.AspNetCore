namespace Stackworx.AspNetCore.DevTools;

/// <summary>
/// Builds a complete development login URL from the configured server addresses.
/// </summary>
public static class DevelopmentAuthLoginUrlBuilder
{
    /// <summary>
    /// Builds the development login URL containing <paramref name="token"/> as a query parameter.
    /// Prefers HTTPS addresses and normalises wildcard hosts to <c>localhost</c>.
    /// </summary>
    /// <param name="token">The development auth token to embed in the URL.</param>
    /// <param name="loginPath">The login path. Defaults to <c>/account/login</c>.</param>
    public static string Build(string token, string loginPath = "/account/login")
    {
        var rawUrls = Environment.GetEnvironmentVariable("ASPNETCORE_URLS");
        if (string.IsNullOrWhiteSpace(rawUrls))
        {
            return $"{loginPath}?t={Uri.EscapeDataString(token)}";
        }

        Uri? selectedUrl = null;

        foreach (var candidate in rawUrls.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!Uri.TryCreate(candidate, UriKind.Absolute, out var parsedUrl))
            {
                continue;
            }

            if (string.Equals(parsedUrl.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                selectedUrl = parsedUrl;
                break;
            }

            selectedUrl ??= parsedUrl;
        }

        if (selectedUrl is null)
        {
            return $"{loginPath}?t={Uri.EscapeDataString(token)}";
        }

        var host = selectedUrl.Host;
        if (host is "+" or "*" or "0.0.0.0" or "::" or "[::]")
        {
            host = "localhost";
        }

        var builder = new UriBuilder(selectedUrl)
        {
            Host = host,
            Path = loginPath,
            Query = $"t={Uri.EscapeDataString(token)}",
        };

        return builder.Uri.ToString();
    }
}
