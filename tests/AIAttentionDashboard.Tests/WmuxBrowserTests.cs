namespace AIAttentionDashboard.Tests;

public class WmuxBrowserTests
{
    [Fact]
    public void NewSurfaceId_ReadsTheNewTab() =>
        Assert.Equal("surf-7", WmuxBrowser.NewSurfaceId("""
            {
              "surfaceId": "surf-7",
              "paneId": "pane-2"
            }
            """));

    [Fact]
    public void NewSurfaceId_WhenWmuxReportsAnError_IsNull() =>
        Assert.Null(WmuxBrowser.NewSurfaceId("""{ "error": "No unlocked panes in workspace ws-1" }"""));

    [Fact]
    public void NewSurfaceId_WhenOutputIsNotJson_IsNull() =>
        Assert.Null(WmuxBrowser.NewSurfaceId("wmux is not running"));

    [Fact]
    public void NewTabArguments_AddsABrowserTab() =>
        Assert.Equal("new-surface --type browser", string.Join(' ', WmuxBrowser.NewTabArguments));

    [Fact]
    public void OpenArguments_LoadsTheDashboardInTheNewTab() =>
        Assert.Equal(
            "browser open http://127.0.0.1:5000/ --surface surf-7",
            string.Join(' ', WmuxBrowser.OpenArguments("surf-7", new Uri("http://127.0.0.1:5000/"))));
}
