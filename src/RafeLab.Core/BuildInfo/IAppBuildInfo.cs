namespace RafeLab.Core.BuildInfo;

/// <summary>
/// Exposes read-only compile-time and channel slot metadata for the running RafeLab binary.
/// </summary>
public interface IAppBuildInfo
{
    /// <summary>
    /// Gets the active release channel / version slot (<see cref="AppChannel.Stable"/> or <see cref="AppChannel.Dev"/>).
    /// </summary>
    AppChannel Channel { get; }

    /// <summary>
    /// Gets the platform application identifier (for example, <c>com.rafestudios.rafelab</c> or <c>com.rafestudios.rafelab.dev</c>).
    /// </summary>
    string ApplicationId { get; }

    /// <summary>
    /// Gets the display application title configured for the active channel (for example, <c>RafeLab</c> or <c>RafeLab Dev</c>).
    /// </summary>
    string ApplicationTitle { get; }

    /// <summary>
    /// Gets the short semantic version string of the application build.
    /// </summary>
    string Version { get; }

    /// <summary>
    /// Gets the full informational version string, including any commit or channel suffixes.
    /// </summary>
    string InformationalVersion { get; }

    /// <summary>
    /// Gets the target platform or framework identifier (for example, <c>net11.0-maccatalyst</c> or <c>net11.0</c>).
    /// </summary>
    string TargetPlatform { get; }

    /// <summary>
    /// Gets a value indicating whether the running binary belongs to the isolated <see cref="AppChannel.Dev"/> slot.
    /// </summary>
    bool IsDevelopmentSlot { get; }
}
