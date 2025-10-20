using System.Diagnostics;

namespace Bp.Core.Utilities;

public static class ProcessRunner
{
    public static async Task RunAsync(
        string fileName,
        string arguments,
        string? workingDirectory = null,
        CancellationToken cancellationToken = default)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        if (!string.IsNullOrWhiteSpace(workingDirectory))
        {
            startInfo.WorkingDirectory = workingDirectory;
        }

        using var process = Process.Start(startInfo);
        if (process is null)
        {
            throw new InvalidOperationException($"Failed to start process '{fileName}'.");
        }

        var stdOutTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var stdErrTask = process.StandardError.ReadToEndAsync(cancellationToken);

        await Task.WhenAll(process.WaitForExitAsync(cancellationToken), stdOutTask, stdErrTask);

        if (process.ExitCode != 0)
        {
            var error = await stdErrTask;
            if (string.IsNullOrWhiteSpace(error))
            {
                error = await stdOutTask;
            }

            throw new InvalidOperationException($"Process '{fileName} {arguments}' failed with exit code {process.ExitCode}. {error}");
        }
    }
}
