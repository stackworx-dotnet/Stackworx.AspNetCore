namespace Stackworx.AspNetCore.DevTools;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

/// <summary>
/// Intercepts requests to the configured login path that carry a development auth token
/// query parameter, validates the token, and invokes the configured sign-in callback.
/// </summary>
public sealed class DevelopmentAuthTokenMiddleware(
    RequestDelegate next,
    DevelopmentAuthTokenProvider developmentAuthTokenProvider,
    IOptions<DevelopmentAuthMiddlewareOptions> options,
    ILogger<DevelopmentAuthTokenMiddleware> logger)
{
    /// <inheritdoc cref="IMiddleware.InvokeAsync"/>
    public async Task InvokeAsync(HttpContext context)
    {
        var loginPath = options.Value.LoginPath;

        if (context.Request.Path.Equals(loginPath, StringComparison.OrdinalIgnoreCase)
            && context.Request.Query.TryGetValue("t", out var token))
        {
            if (await this.TryAuthenticateAsync(token.ToString(), context.RequestServices).ConfigureAwait(false))
            {
                this.RedirectAfterValidation(context);
            }
            else
            {
                logger.LogWarning("Rejected invalid development auth token.");
                this.RedirectWithoutToken(context);
            }

            return;
        }

        await next(context).ConfigureAwait(false);
    }

    private async Task<bool> TryAuthenticateAsync(string incomingToken, IServiceProvider services)
    {
        if (!developmentAuthTokenProvider.IsValid(incomingToken))
        {
            return false;
        }

        var onSignIn = options.Value.OnSignInAsync
            ?? throw new InvalidOperationException(
                $"{nameof(DevelopmentAuthMiddlewareOptions)}.{nameof(DevelopmentAuthMiddlewareOptions.OnSignInAsync)} must be configured.");

        await onSignIn(services).ConfigureAwait(false);
        return true;
    }

    private void RedirectAfterValidation(HttpContext context)
    {
        if (context.Request.Query.TryGetValue("returnUrl", out var returnUrl)
            && this.IsSafeRedirectUrl(returnUrl.ToString()))
        {
            context.Response.Redirect(returnUrl.ToString());
            return;
        }

        context.Response.Redirect("/");
    }

    private void RedirectWithoutToken(HttpContext context)
    {
        var queryBuilder = new QueryBuilder();

        foreach (var (key, values) in context.Request.Query)
        {
            if (string.Equals(key, "t", StringComparison.Ordinal))
            {
                continue;
            }

            foreach (var value in values)
            {
                queryBuilder.Add(key, value ?? string.Empty);
            }
        }

        context.Response.Redirect($"{context.Request.Path}{queryBuilder.ToQueryString()}");
    }

    private bool IsSafeRedirectUrl(string returnUrl)
    {
        return !string.IsNullOrWhiteSpace(returnUrl)
               && returnUrl.StartsWith("/", StringComparison.Ordinal)
               && !returnUrl.StartsWith("//", StringComparison.Ordinal)
               && !returnUrl.StartsWith("/\\", StringComparison.Ordinal)
               && Uri.TryCreate(returnUrl, UriKind.Relative, out _);
    }
}
