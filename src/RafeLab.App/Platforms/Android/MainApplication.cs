using Android.App;
using Android.Runtime;

namespace RafeLab.App;

/// <summary>
/// Android application class bootstrapping <see cref="MauiProgram"/>.
/// </summary>
[Application]
public class MainApplication : MauiApplication
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MainApplication"/> class.
    /// </summary>
    /// <param name="handle">The native JNI handle.</param>
    /// <param name="ownership">The handle ownership semantics.</param>
    public MainApplication(IntPtr handle, JniHandleOwnership ownership)
        : base(handle, ownership)
    {
    }

    /// <inheritdoc />
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
