using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using RafeLab.Client;
using RafeLab.Core.BuildInfo;

namespace RafeLab.Tests.Client;

public sealed class ClientShellTests : BunitContext
{
    [Fact]
    public void RafeLabRoutes_RendersHomePageInsideRafenelyFoundationShell()
    {
        Services.AddRafeLabClient();

        IRenderedComponent<RafeLabRoutes> cut = Render<RafeLabRoutes>();

        var shell = cut.Find(".rf-shell");
        Assert.Equal("dark", shell.GetAttribute("data-theme"));
        Assert.Equal("RafeLab", cut.Find(".rf-nav-brand").TextContent.Trim());

        string[] navLabels = cut
            .FindAll(".rf-nav-label")
            .Select(element => element.TextContent.Trim())
            .ToArray();

        Assert.Equal(["Inicio", "SpaceArcade", "BridgeSandbox", "Ajustes"], navLabels);
        Assert.NotNull(cut.Find("[data-page='home']"));
        Assert.Equal("stable", cut.Find(".rl-badge").GetAttribute("data-channel"));
    }

    [Fact]
    public void RafeLabRoutes_AppliesInjectedDevChannelMetadataAndNavigatesToModulePlaceholders()
    {
        IAppBuildInfo devBuildInfo = Substitute.For<IAppBuildInfo>();
        devBuildInfo.Channel.Returns(AppChannel.Dev);
        devBuildInfo.ApplicationId.Returns(AppBuildInfo.DevApplicationId);
        devBuildInfo.ApplicationTitle.Returns(AppBuildInfo.DevApplicationTitle);
        devBuildInfo.Version.Returns("1.0.0");
        devBuildInfo.InformationalVersion.Returns("1.0.0-dev");
        devBuildInfo.TargetPlatform.Returns("net11.0-maccatalyst");
        devBuildInfo.IsDevelopmentSlot.Returns(true);

        Services.AddRafeLabClient(devBuildInfo);

        IRenderedComponent<RafeLabRoutes> cut = Render<RafeLabRoutes>();

        Assert.Equal("RafeLab Dev", cut.Find(".rf-nav-brand").TextContent.Trim());
        Assert.Equal("dev", cut.Find(".rl-badge").GetAttribute("data-channel"));
        Assert.Contains(AppBuildInfo.DevApplicationId, cut.Markup, StringComparison.Ordinal);

        NavigationManager navigation = Services.GetRequiredService<NavigationManager>();

        navigation.NavigateTo("/arcade");
        Assert.NotNull(cut.Find("[data-page='space-arcade']"));

        navigation.NavigateTo("/sandbox");
        Assert.NotNull(cut.Find("[data-page='bridge-sandbox']"));
        Assert.Contains(AppBuildInfo.DevApplicationId, cut.Markup, StringComparison.Ordinal);

        navigation.NavigateTo("/settings");
        Assert.NotNull(cut.Find(".rf-settings-page"));
    }
}
