using System.Diagnostics;

namespace AIAttentionDashboard;

/// <summary>Runs another program, such as a terminal multiplexer's command-line tool, and reads what it prints.</summary>
internal static class ExternalCommand
{
    /// <returns>The command's output, or null if it couldn't start, failed, or took longer than the timeout (10 seconds by default).</returns>
    public static string? Run(string fileName, string[] arguments, TimeSpan? timeout = null)
    {
        try
        {
            using var process = Process.Start(CreateStartInfo(fileName, arguments));
            if (process is null)
            {
                return null;
            }
            var output = process.StandardOutput.ReadToEndAsync();
            process.StandardError.ReadToEnd();
            if (!process.WaitForExit(timeout ?? TimeSpan.FromSeconds(10)) || process.ExitCode != 0)
            {
                return null;
            }
            return output.Result;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return null; // The program isn't installed.
        }
    }

    private static ProcessStartInfo CreateStartInfo(string fileName, string[] arguments)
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
        return startInfo;
    }
}