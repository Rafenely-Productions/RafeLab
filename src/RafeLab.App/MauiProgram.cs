using Microsoft.Extensions.Logging;
using RafeLab.App.BuildInfo;
using RafeLab.Client;
using RafeLab.Core.BuildInfo;

namespace RafeLab.App;

/// <summary>
/// Composition Root for the <c>RafeLab.App</c> .NET MAUI Blazor Hybrid host.
/// </summary>
public static class MauiProgram
{
    /// <summary>
    /// Creates and configures the <see cref="MauiApp"/> instance, wiring <c>RafeLab.Client</c>
    /// and <c>Rafenely.UI.Foundation</c> together with compile-time channel metadata.
    /// </summary>
    /// <returns>The configured <see cref="MauiApp"/>.</returns>
    public static MauiApp CreateMauiApp()
    {
        MauiAppBuilder builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

        IAppBuildInfo buildInfo = AssemblyAppBuildInfoProvider.CreateFromHostAssembly();
        builder.Services.AddRafeLabClient(buildInfo);

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
