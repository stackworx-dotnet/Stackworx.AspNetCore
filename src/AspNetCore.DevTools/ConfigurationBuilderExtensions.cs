// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.Configuration;

using Microsoft.Extensions.Configuration.Json;

/// <summary>
/// Extension methods for <see cref="IConfigurationBuilder"/>.
/// </summary>
public static class ConfigurationBuilderExtensions
{
    /// <summary>
    /// Inserts a JSON configuration file immediately after the last existing JSON file source
    /// (typically <c>appsettings.[Environment].json</c>), so the new file can override
    /// environment-specific settings without disrupting the standard configuration order.
    /// </summary>
    /// <param name="builder">The <see cref="IConfigurationBuilder"/> to modify.</param>
    /// <param name="path">Path to the JSON file, relative to the file provider root.</param>
    /// <param name="optional">Whether the file is optional.</param>
    /// <param name="reloadOnChange">Whether the configuration reloads when the file changes.</param>
    /// <returns>The same <see cref="IConfigurationBuilder"/> for chaining.</returns>
    public static IConfigurationBuilder AddLocalJsonSettings(
        this IConfigurationBuilder builder,
        string path = "appsettings.Local.json",
        bool optional = true,
        bool reloadOnChange = false)
    {
        var jsonFileSource = new JsonConfigurationSource
        {
            FileProvider = null,
            Path = path,
            Optional = optional,
            ReloadOnChange = reloadOnChange,
        };
        jsonFileSource.ResolveFileProvider();

        // Insert directly after appsettings.[environment].json so local overrides take priority.
        var lastJsonFileSource = builder.Sources.LastOrDefault(s => s is FileConfigurationSource);
        ArgumentNullException.ThrowIfNull(lastJsonFileSource);

        var indexOfLastJsonFileSource = builder.Sources.IndexOf(lastJsonFileSource);
        builder.Sources.Insert(
            indexOfLastJsonFileSource == -1
                ? builder.Sources.Count
                : indexOfLastJsonFileSource + 1,
            jsonFileSource);

        return builder;
    }
}
