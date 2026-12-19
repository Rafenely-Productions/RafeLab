using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RafeLab.Core.BuildInfo;
using Rafenely.UI.Foundation;
using Rafenely.UI.Foundation.Configuration;
using Rafenely.UI.Foundation.Layout;

namespace RafeLab.Client;

/// <summary>
/// Dependency injection registration extensions for connecting <c>RafeLab.Client</c> views
/// and navigation routes into <c>Rafenely.UI.Foundation</c>.
/// </summary>
public static class RafeLabClientServiceCollectionExtensions
{
    private static readonly Assembly[] s_additionalRouterAssemblies =
    [
        typeof(RafenelyMainLayout).Assembly
    ];

    /// <summary>
    /// Gets the additional Blazor router assemblies required so foundation pages (such as <c>/settings</c>)
    /// are discoverable alongside <c>RafeLab.Client</c> pages.
    /// </summary>
    public static IReadOnlyList<Assembly> AdditionalRouterAssemblies => s_additionalRouterAssemblies;

    /// <summary>
    /// Registers <c>RafeLab.Client</c> services, build slot metadata (<see cref="IAppBuildInfo"/>),
    /// and the <c>Rafenely.UI.Foundation</c> shell navigation configuration.
    /// </summary>
    /// <param name="services">The dependency injection service collection.</param>
    /// <param name="buildInfo">
    /// Optional build metadata provided by the host (for example, MSBuild channel slot properties from <c>RafeLab.App</c>).
    /// When omitted, a safe <see cref="AppChannel.Stable"/> fallback is registered if no <see cref="IAppBuildInfo"/> exists yet.
    /// </param>
    /// <param name="configureUi">Optional callback to further customize <see cref="RafenelyUIOptions"/>.</param>
    /// <returns>The configured <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddRafeLabClient(
        this IServiceCollection services,
        IAppBuildInfo? buildInfo = null,
        Action<RafenelyUIOptions>? configureUi = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        if (buildInfo is not null)
        {
            services.AddSingleton(buildInfo);
        }
        else
        {
            services.TryAddSingleton<IAppBuildInfo>(_ => AppBuildInfo.CreateFallback());
        }

        string appTitle = string.IsNullOrWhiteSpace(buildInfo?.ApplicationTitle)
            ? AppBuildInfo.StableApplicationTitle
            : buildInfo.ApplicationTitle;

        services.AddRafenelyUI(options =>
        {
            options
                .WithAppTitle(appTitle)
                .WithDefaultTheme(RafenelyUIOptions.DarkTheme)
                .AddNavItem("Inicio", "/", icon: "⌂", order: 0, exactMatch: true)
                .AddNavItem("SpaceArcade", "/arcade", icon: "◈", order: 1)
                .AddNavItem("BridgeSandbox", "/sandbox", icon: "⇄", order: 2)
                .AddNavItem("Ajustes", "/settings", icon: "⚙", order: 3);

            configureUi?.Invoke(options);
        });

        return services;
    }
}
