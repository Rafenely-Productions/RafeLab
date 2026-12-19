using System.Reflection;
using RafeLab.Core.BuildInfo;
using RafeLab.Core.Common;

namespace RafeLab.App.BuildInfo;

/// <summary>
/// Reads compile-time MSBuild <see cref="AssemblyMetadataAttribute"/> entries emitted by <c>RafeLab.App.csproj</c>
/// to construct the runtime <see cref="IAppBuildInfo"/> describing the active channel slot.
/// </summary>
internal static class AssemblyAppBuildInfoProvider
{
    /// <summary>
    /// Builds an <see cref="IAppBuildInfo"/> snapshot from the host assembly metadata,
    /// falling back safely to <see cref="AppChannel.Stable"/> defaults when any attribute is absent.
    /// </summary>
    /// <returns>The resolved <see cref="IAppBuildInfo"/> instance.</returns>
    public static IAppBuildInfo CreateFromHostAssembly()
    {
        Assembly hostAssembly = typeof(MauiProgram).Assembly;
        Dictionary<string, string> metadata = hostAssembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Where(attr => !string.IsNullOrWhiteSpace(attr.Key))
            .GroupBy(attr => attr.Key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.Last().Value ?? string.Empty,
                StringComparer.OrdinalIgnoreCase);

        metadata.TryGetValue("RafeChannel", out string? rawChannel);
        Result<AppChannel> channelResult = AppChannelParser.Parse(rawChannel);
        AppChannel channel = channelResult.IsSuccess ? channelResult.Value : AppChannel.Stable;

        AppBuildInfo fallback = AppBuildInfo.CreateFallback(channel);

        string applicationId = GetOrDefault(metadata, "RafeApplicationId", fallback.ApplicationId);
        string applicationTitle = GetOrDefault(metadata, "RafeApplicationTitle", fallback.ApplicationTitle);
        string version = GetOrDefault(metadata, "RafeDisplayVersion", fallback.Version);
        string targetPlatform = GetOrDefault(metadata, "RafeTargetFramework", fallback.TargetPlatform);

        string? informationalVersion = hostAssembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion;

        Result<AppBuildInfo> buildInfoResult = AppBuildInfo.Create(
            channel: channel,
            applicationId: applicationId,
            applicationTitle: applicationTitle,
            version: version,
            informationalVersion: string.IsNullOrWhiteSpace(informationalVersion)
                ? (channel == AppChannel.Dev ? $"{version}-dev" : version)
                : informationalVersion,
            targetPlatform: targetPlatform);

        return buildInfoResult.IsSuccess ? buildInfoResult.Value : fallback;
    }

    private static string GetOrDefault(Dictionary<string, string> metadata, string key, string fallback)
    {
        return metadata.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value)
            ? value
            : fallback;
    }
}
