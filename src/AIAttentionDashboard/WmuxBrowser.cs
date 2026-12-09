using System.Text.Json;

namespace AIAttentionDashboard;

/// <summary>Opens the dashboard as a browser tab in wmux, the Windows terminal multiplexer.</summary>
/// <remarks>
/// `wmux new-surface` can't choose a pane yet, so the tab opens in the workspace's first unlocked pane,
/// which may not be the pane that ran the command.
/// </remarks>
internal static class WmuxBrowser
{
    // Loading the page in a new browser tab can take wmux several seconds.
    private static readonly TimeSpan OpenTimeout = TimeSpan.FromSeconds(30);

    /// <returns>True if wmux opened the tab, false if this isn't running inside wmux or wmux couldn't do it.</returns>
    public static bool TryOpen(Uri uri)
    {
        if (Environment.GetEnvironmentVariable("WMUX_SURFACE_ID") is null)
        {
            return false;
        }
        var wmux = Environment.GetEnvironmentVariable("WMUX_CLI") ?? "wmux";
        var created = ExternalCommand.Run(wmux, NewTabArguments);
        var surface = created is null ? null : NewSurfaceId(created);
        if (surface is null)
        {
            return false;
        }
        if (ExternalCommand.Run(wmux, OpenArguments(surface, uri), OpenTimeout) is not null)
        {
            return true;
        }
        ExternalCommand.Run(wmux, ["close-surface", surface]);
        return false;
    }

    internal static readonly string[] NewTabArguments = ["new-surface", "--type", "browser"];

    /// <returns>The id of the tab `wmux new-surface` made, or null if the output doesn't say.</returns>
    internal static string? NewSurfaceId(string newSurfaceJson)
    {
        try
        {
            using var document = JsonDocument.Parse(newSurfaceJson);
            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("surfaceId", out var surface)
                ? surface.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    internal static string[] OpenArguments(string surface, Uri uri) =>
        ["browser", "open", uri.ToString(), "--surface", surface];
}
