using UIKit;

namespace RafeLab.App;

/// <summary>
/// Entry point for the Mac Catalyst host process.
/// </summary>
internal static class Program
{
    private static void Main(string[] args)
    {
        UIApplication.Main(args, null, typeof(AppDelegate));
    }
}
