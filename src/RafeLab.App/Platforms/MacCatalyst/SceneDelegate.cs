using System.Diagnostics.CodeAnalysis;
using Foundation;

namespace RafeLab.App;

/// <summary>
/// Mac Catalyst scene delegate for RafeLab windows.
/// </summary>
[Register("SceneDelegate")]
[SuppressMessage(
    "Naming",
    "CA1711:Identifiers should not have incorrect suffix",
    Justification = "Required by Apple Mac Catalyst UIKit scene delegate convention and Info.plist registration.")]
public class SceneDelegate : MauiUISceneDelegate
{
}
