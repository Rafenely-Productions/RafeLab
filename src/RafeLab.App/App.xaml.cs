using RafeLab.Core.BuildInfo;

namespace RafeLab.App;

/// <summary>
/// Root .NET MAUI <see cref="Application"/> host for RafeLab.
/// </summary>
public partial class App : Application
{
    private readonly IAppBuildInfo _buildInfo;

    /// <summary>
    /// Initializes a new instance of the <see cref="App"/> class.
    /// </summary>
    /// <param name="buildInfo">The compile-time channel and version metadata injected by DI.</param>
    public App(IAppBuildInfo buildInfo)
    {
        ArgumentNullException.ThrowIfNull(buildInfo);
        _buildInfo = buildInfo;
        InitializeComponent();
    }

    /// <inheritdoc />
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new MainPage())
        {
            Title = _buildInfo.ApplicationTitle
        };
    }
}
