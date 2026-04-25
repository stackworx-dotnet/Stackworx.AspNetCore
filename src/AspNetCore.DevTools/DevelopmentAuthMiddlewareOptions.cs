namespace Stackworx.AspNetCore.DevTools;

using Microsoft.AspNetCore.Http;

/// <summary>
/// Options for <see cref="DevelopmentAuthTokenMiddleware"/>.
/// </summary>
public sealed class DevelopmentAuthMiddlewareOptions
{
    /// <summary>
    /// Gets or sets the path that accepts the development auth token query parameter.
    /// Defaults to <c>/account/login</c>.
    /// </summary>
    public PathString LoginPath { get; set; } = "/account/login";

    /// <summary>
    /// Gets or sets the callback invoked to sign in the development user.
    /// The <see cref="IServiceProvider"/> supplied is the request-scoped provider.
    /// </summary>
    public Func<IServiceProvider, Task>? OnSignInAsync { get; set; }
}
