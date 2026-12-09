namespace AIAttentionDashboard.Tests;

public class CmuxBrowserTests
{
    [Fact]
    public void CallerPane_ReadsThePaneThatRanTheCommand() =>
        Assert.Equal("pane:69", CmuxBrowser.CallerPane("""
            {
              "caller" : { "pane_ref" : "pane:69", "surface_ref" : "surface:95" },
              "focused" : { "pane_ref" : "pane:12", "surface_ref" : "surface:40" }
            }
            """));

    [Fact]
    public void CallerPane_WhenThereIsNoCaller_IsNull() =>
        Assert.Null(CmuxBrowser.CallerPane("""{ "focused" : { "pane_ref" : "pane:12" } }"""));

    [Fact]
    public void CallerPane_WhenOutputIsNotJson_IsNull() =>
        Assert.Null(CmuxBrowser.CallerPane("Error: not connected"));

    [Fact]
    public void NewTabArguments_AddsABrowserTabToThePaneWithoutFocusingIt() =>
        Assert.Equal(
            "new-surface --type browser --pane pane:69 --url http://127.0.0.1:5000/ --focus false",
            string.Join(' ', CmuxBrowser.NewTabArguments("pane:69", new Uri("http://127.0.0.1:5000/"))));
}
