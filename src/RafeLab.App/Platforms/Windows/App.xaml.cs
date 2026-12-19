namespace RafeLab.App.WinUI;

/// <summary>
/// Provides Windows-specific application behavior supplementing the default WinUI application class.
/// </summary>
public partial class App : MauiWinUIApplication
{
    /// <summary>
    /// Initializes the singleton WinUI application object.
    /// </summary>
    public App()
    {
        InitializeComponent();
    }

    /// <inheritdoc />
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
