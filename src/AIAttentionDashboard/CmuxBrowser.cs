using System.Diagnostics;
using System.Text.Json;

namespace AIAttentionDashboard;

/// <summary>Opens the dashboard as a browser tab in the cmux pane that ran the command.</summary>
internal static class CmuxBrowser
{
    /// <returns>True if cmux opened the tab, false if this isn't running inside cmux or cmux couldn't do it.</returns>
    public static bool TryOpen(Uri uri)
    {
        if (Environment.GetEnvironmentVariable("CMUX_SURFACE_ID") is null)
        {
            return false;
        }
        var cmux = Environment.GetEnvironmentVariable("CMUX_BUNDLED_CLI_PATH") ?? "cmux";
        var identify = Run(cmux, ["--json", "identify"]);
        var pane = identify is null ? null : CallerPane(identify);
        return pane is not null && Run(cmux, NewTabArguments(pane, uri)) is not null;
    }

    /// <returns>The pane of the surface that ran `cmux identify`, or null if the output doesn't say.</returns>
    internal static string? CallerPane(string identifyJson)
    {
        try
        {
            using var document = JsonDocument.Parse(identifyJson);
            return document.RootElement.TryGetProperty("caller", out var caller)
                && caller.TryGetProperty("pane_ref", out var pane)
                ? pane.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    internal static string[] NewTabArguments(string pane, Uri uri) =>
        ["new-surface", "--type", "browser", "--pane", pane, "--url", uri.ToString(), "--focus", "false"];

    /// <returns>The command's output, or null if it couldn't start or failed.</returns>
    private static string? Run(string fileName, string[] arguments)
    {
        var startInfo = new ProcessStartInfo(fileName)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }
        try
        {
            using var process = Process.Start(startInfo);
            if (process is null)
            {
                return null;
            }
            var output = process.StandardOutput.ReadToEndAsync();
            process.StandardError.ReadToEnd();
            if (!process.WaitForExit(TimeSpan.FromSeconds(10)) || process.ExitCode != 0)
            {
                return null;
            }
            return output.Result;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return null; // cmux isn't installed.
        }
    }
}
