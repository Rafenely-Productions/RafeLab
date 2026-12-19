using RafeLab.Core.Common;

namespace RafeLab.Core.BuildInfo;

/// <summary>
/// Immutable implementation of <see cref="IAppBuildInfo"/> describing the active channel and build metadata.
/// </summary>
/// <param name="Channel">The active release channel / version slot.</param>
/// <param name="ApplicationId">The application identifier configured at build time.</param>
/// <param name="ApplicationTitle">The display title configured at build time.</param>
/// <param name="Version">The short version string.</param>
/// <param name="InformationalVersion">The full informational version string.</param>
/// <param name="TargetPlatform">The target platform or framework identifier.</param>
public sealed record AppBuildInfo(
    AppChannel Channel,
    string ApplicationId,
    string ApplicationTitle,
    string Version,
    string InformationalVersion,
    string TargetPlatform) : IAppBuildInfo
{
    /// <summary>
    /// Default application identifier for the <see cref="AppChannel.Stable"/> slot.
    /// </summary>
    public const string StableApplicationId = "com.rafestudios.rafelab";

    /// <summary>
    /// Default application identifier for the <see cref="AppChannel.Dev"/> slot.
    /// </summary>
    public const string DevApplicationId = "com.rafestudios.rafelab.dev";

    /// <summary>
    /// Default display title for the <see cref="AppChannel.Stable"/> slot.
    /// </summary>
    public const string StableApplicationTitle = "RafeLab";

    /// <summary>
    /// Default display title for the <see cref="AppChannel.Dev"/> slot.
    /// </summary>
    public const string DevApplicationTitle = "RafeLab Dev";

    /// <summary>
    /// Error code returned when required build metadata fields are missing or whitespace.
    /// </summary>
    public const string InvalidMetadataErrorCode = "Common.InvalidArgument";

    /// <inheritdoc />
    public bool IsDevelopmentSlot => Channel == AppChannel.Dev;

    /// <summary>
    /// Validates and creates an <see cref="AppBuildInfo"/> instance using the <see cref="Result{T}"/> pattern.
    /// </summary>
    /// <param name="channel">The active release channel.</param>
    /// <param name="applicationId">The non-empty application identifier.</param>
    /// <param name="applicationTitle">The non-empty application display title.</param>
    /// <param name="version">The non-empty short version string.</param>
    /// <param name="informationalVersion">Optional full informational version; defaults to <paramref name="version"/> when empty.</param>
    /// <param name="targetPlatform">Optional target platform identifier; defaults to <c>"net11.0"</c> when empty.</param>
    /// <returns>A successful <see cref="Result{T}"/> containing the validated <see cref="AppBuildInfo"/>, or a failure.</returns>
    public static Result<AppBuildInfo> Create(
        AppChannel channel,
        string applicationId,
        string applicationTitle,
        string version,
        string? informationalVersion = null,
        string? targetPlatform = null)
    {
        if (string.IsNullOrWhiteSpace(applicationId))
        {
            return Result.Failure<AppBuildInfo>(InvalidMetadataErrorCode, "ApplicationId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(applicationTitle))
        {
            return Result.Failure<AppBuildInfo>(InvalidMetadataErrorCode, "ApplicationTitle cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(version))
        {
            return Result.Failure<AppBuildInfo>(InvalidMetadataErrorCode, "Version cannot be empty.");
        }

        string trimmedVersion = version.Trim();
        string resolvedInformational = string.IsNullOrWhiteSpace(informationalVersion)
            ? trimmedVersion
            : informationalVersion.Trim();
        string resolvedPlatform = string.IsNullOrWhiteSpace(targetPlatform)
            ? "net11.0"
            : targetPlatform.Trim();

        return Result.Success(new AppBuildInfo(
            Channel: channel,
            ApplicationId: applicationId.Trim(),
            ApplicationTitle: applicationTitle.Trim(),
            Version: trimmedVersion,
            InformationalVersion: resolvedInformational,
            TargetPlatform: resolvedPlatform));
    }

    /// <summary>
    /// Creates a deterministic default <see cref="AppBuildInfo"/> for the specified <paramref name="channel"/>,
    /// suitable for standalone client rendering and automated tests.
    /// </summary>
    /// <param name="channel">The release channel to represent. Defaults to <see cref="AppChannel.Stable"/>.</param>
    /// <param name="version">The version string. Defaults to <c>"1.0.0"</c>.</param>
    /// <param name="targetPlatform">The target platform string. Defaults to <c>"net11.0"</c>.</param>
    /// <returns>A valid <see cref="AppBuildInfo"/> instance.</returns>
    public static AppBuildInfo CreateFallback(
        AppChannel channel = AppChannel.Stable,
        string version = "1.0.0",
        string targetPlatform = "net11.0")
    {
        bool isDev = channel == AppChannel.Dev;
        return new AppBuildInfo(
            Channel: channel,
            ApplicationId: isDev ? DevApplicationId : StableApplicationId,
            ApplicationTitle: isDev ? DevApplicationTitle : StableApplicationTitle,
            Version: version,
            InformationalVersion: isDev ? $"{version}-dev" : version,
            TargetPlatform: targetPlatform);
    }
}
