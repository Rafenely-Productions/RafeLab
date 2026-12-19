using RafeLab.Core.Common;

namespace RafeLab.Core.BuildInfo;

/// <summary>
/// Identifies the isolated installation slot / release channel compiled into a RafeLab binary.
/// </summary>
public enum AppChannel
{
    /// <summary>
    /// Stable production-like sandbox channel (<c>com.rafestudios.rafelab</c>).
    /// </summary>
    Stable = 0,

    /// <summary>
    /// Development side-by-side slot channel (<c>com.rafestudios.rafelab.dev</c>).
    /// </summary>
    Dev = 1
}

/// <summary>
/// Parses and formats <see cref="AppChannel"/> identifiers used across MSBuild properties and runtime diagnostics.
/// </summary>
public static class AppChannelParser
{
    /// <summary>
    /// Canonical MSBuild / metadata identifier for the stable channel.
    /// </summary>
    public const string StableId = "stable";

    /// <summary>
    /// Canonical MSBuild / metadata identifier for the development channel.
    /// </summary>
    public const string DevId = "dev";

    /// <summary>
    /// Error code returned when a channel string does not match a known <see cref="AppChannel"/>.
    /// </summary>
    public const string UnknownChannelErrorCode = "BuildInfo.UnknownChannel";

    /// <summary>
    /// Parses a raw channel identifier into an <see cref="AppChannel"/> without throwing on unknown input.
    /// </summary>
    /// <param name="value">The raw channel value (for example, <c>"stable"</c> or <c>"dev"</c>).</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> containing the parsed <see cref="AppChannel"/>,
    /// or a failure with <see cref="UnknownChannelErrorCode"/> if unrecognized.
    /// </returns>
    public static Result<AppChannel> Parse(string? value)
    {
        if (string.Equals(value?.Trim(), StableId, StringComparison.OrdinalIgnoreCase))
        {
            return Result.Success(AppChannel.Stable);
        }

        if (string.Equals(value?.Trim(), DevId, StringComparison.OrdinalIgnoreCase))
        {
            return Result.Success(AppChannel.Dev);
        }

        return Result.Failure<AppChannel>(
            UnknownChannelErrorCode,
            $"Unrecognized RafeLab channel '{value ?? "<null>"}'. Expected '{StableId}' or '{DevId}'.");
    }

    /// <summary>
    /// Returns the canonical lowercase identifier for <paramref name="channel"/>.
    /// </summary>
    /// <param name="channel">The channel to convert.</param>
    /// <returns><c>"dev"</c> for <see cref="AppChannel.Dev"/>; otherwise <c>"stable"</c>.</returns>
    public static string ToChannelId(this AppChannel channel) =>
        channel == AppChannel.Dev ? DevId : StableId;

    /// <summary>
    /// Returns the human-readable label for <paramref name="channel"/>.
    /// </summary>
    /// <param name="channel">The channel to format.</param>
    /// <returns><c>"Dev"</c> for <see cref="AppChannel.Dev"/>; otherwise <c>"Stable"</c>.</returns>
    public static string ToDisplayName(this AppChannel channel) =>
        channel == AppChannel.Dev ? "Dev" : "Stable";
}
