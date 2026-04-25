// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.DependencyInjection;

using Stackworx.AspNetCore.DevTools;

/// <summary>
/// Extension methods for registering development auth services.
/// </summary>
public static class DevelopmentAuthServiceCollectionExtensions
{
    /// <summary>
    /// Registers development auth services: <see cref="DevelopmentAuthTokenProvider"/> (singleton)
    /// and <see cref="DevelopmentAuthMiddlewareOptions"/> configured via <paramref name="configure"/>.
    /// </summary>
    /// <remarks>
    /// After calling this method, add <see cref="DevelopmentAuthTokenMiddleware"/> to the pipeline
    /// with <c>app.UseMiddleware&lt;DevelopmentAuthTokenMiddleware&gt;()</c>.
    /// </remarks>
    public static IServiceCollection AddDevelopmentAuth(
        this IServiceCollection services,
        Action<DevelopmentAuthMiddlewareOptions> configure)
    {
        services.AddSingleton<DevelopmentAuthTokenProvider>();
        services.AddOptions<DevelopmentAuthMiddlewareOptions>()
            .Configure(configure)
            .Validate(
                opts => opts.OnSignInAsync is not null,
                $"{nameof(DevelopmentAuthMiddlewareOptions)}.{nameof(DevelopmentAuthMiddlewareOptions.OnSignInAsync)} must be configured.")
            .ValidateOnStart();

        return services;
    }
}
