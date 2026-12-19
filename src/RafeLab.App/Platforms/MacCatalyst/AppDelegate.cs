using System.Diagnostics.CodeAnalysis;
using Foundation;

namespace RafeLab.App;

/// <summary>
/// Mac Catalyst application delegate bootstrapping <see cref="MauiProgram"/>.
/// </summary>
[Register("AppDelegate")]
[SuppressMessage(
    "Naming",
    "CA1711:Identifiers should not have incorrect suffix",
    Justification = "Required by Apple Mac Catalyst UIKit delegate convention and ObjC runtime registration.")]
public class AppDelegate : MauiUIApplicationDelegate
{
    /// <inheritdoc />
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
