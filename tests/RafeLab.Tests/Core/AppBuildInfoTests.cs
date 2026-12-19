using RafeLab.Core.BuildInfo;
using RafeLab.Core.Common;

namespace RafeLab.Tests.Core;

public sealed class AppBuildInfoTests
{
    [Theory]
    [InlineData("stable", AppChannel.Stable, "stable", "Stable")]
    [InlineData("STABLE", AppChannel.Stable, "stable", "Stable")]
    [InlineData(" dev ", AppChannel.Dev, "dev", "Dev")]
    [InlineData("Dev", AppChannel.Dev, "dev", "Dev")]
    public void ParseChannel_RecognizesStableAndDevCaseInsensitively(
        string raw,
        AppChannel expected,
        string expectedId,
        string expectedDisplay)
    {
        Result<AppChannel> parsed = AppChannelParser.Parse(raw);

        Assert.True(parsed.IsSuccess);
        Assert.Equal(expected, parsed.Value);
        Assert.Equal(expectedId, parsed.Value.ToChannelId());
        Assert.Equal(expectedDisplay, parsed.Value.ToDisplayName());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("canary")]
    public void ParseChannel_ReturnsStructuredFailureForUnknownValue(string? raw)
    {
        Result<AppChannel> parsed = AppChannelParser.Parse(raw);

        Assert.True(parsed.IsFailure);
        Assert.Equal(AppChannelParser.UnknownChannelErrorCode, parsed.Error.Code);
    }

    [Fact]
    public void Create_ValidatesRequiredMetadataAndBuildsImmutableSnapshot()
    {
        Result<AppBuildInfo> result = AppBuildInfo.Create(
            channel: AppChannel.Dev,
            applicationId: " com.rafestudios.rafelab.dev ",
            applicationTitle: " RafeLab Dev ",
            version: " 1.2.3 ",
            informationalVersion: null,
            targetPlatform: "net11.0-android");

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.IsDevelopmentSlot);
        Assert.Equal("com.rafestudios.rafelab.dev", result.Value.ApplicationId);
        Assert.Equal("RafeLab Dev", result.Value.ApplicationTitle);
        Assert.Equal("1.2.3", result.Value.Version);
        Assert.Equal("1.2.3", result.Value.InformationalVersion);
        Assert.Equal("net11.0-android", result.Value.TargetPlatform);
    }

    [Theory]
    [InlineData("", "RafeLab", "1.0.0")]
    [InlineData("com.rafestudios.rafelab", " ", "1.0.0")]
    [InlineData("com.rafestudios.rafelab", "RafeLab", "")]
    public void Create_ReturnsFailureWhenRequiredFieldIsBlank(string appId, string title, string version)
    {
        Result<AppBuildInfo> result = AppBuildInfo.Create(AppChannel.Stable, appId, title, version);

        Assert.True(result.IsFailure);
        Assert.Equal(AppBuildInfo.InvalidMetadataErrorCode, result.Error.Code);
    }

    [Fact]
    public void CreateFallback_ReflectsExpectedSlotDefaults()
    {
        AppBuildInfo stable = AppBuildInfo.CreateFallback(AppChannel.Stable);
        AppBuildInfo dev = AppBuildInfo.CreateFallback(AppChannel.Dev);

        Assert.False(stable.IsDevelopmentSlot);
        Assert.Equal(AppBuildInfo.StableApplicationId, stable.ApplicationId);
        Assert.Equal(AppBuildInfo.StableApplicationTitle, stable.ApplicationTitle);

        Assert.True(dev.IsDevelopmentSlot);
        Assert.Equal(AppBuildInfo.DevApplicationId, dev.ApplicationId);
        Assert.Equal(AppBuildInfo.DevApplicationTitle, dev.ApplicationTitle);
    }
}
