using System.Diagnostics;
using System.ComponentModel;
using Studio.Application.Toolchains.Contracts;
using Studio.Application.Toolchains.Models;

namespace Studio.Infrastructure.Toolchains;

/// <summary>
/// Runs an explicitly configured version query without invoking a shell.
/// Callers should only supply executables the user has chosen to trust.
/// </summary>
public sealed class ProcessToolVersionProbe : IToolVersionProbe
{
    private static readonly TimeSpan MinimumTimeout = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan MaximumTimeout = TimeSpan.FromSeconds(30);

    public async Task<ToolVersionProbeResult> ProbeAsync(
        ToolVersionProbeDefinition definition,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(definition.Arguments);

        if (string.IsNullOrWhiteSpace(definition.ExecutablePath) ||
            !Path.IsPathFullyQualified(definition.ExecutablePath))
        {
            return Failure("Executable path must be an absolute path.");
        }

        if (definition.Timeout < MinimumTimeout || definition.Timeout > MaximumTimeout)
        {
            return Failure("Timeout must be between 100 milliseconds and 30 seconds.");
        }

        if (!File.Exists(definition.ExecutablePath))
        {
            return Failure("Executable file does not exist.");
        }

        if (definition.Arguments.Any(argument => argument is null))
        {
            return Failure("Arguments cannot contain null values.");
        }

        cancellationToken.ThrowIfCancellationRequested();

        var startInfo = new ProcessStartInfo
        {
            FileName = definition.ExecutablePath,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        foreach (var argument in definition.Arguments)
            startInfo.ArgumentList.Add(argument);

        using var process = new Process { StartInfo = startInfo };
        var stopwatch = Stopwatch.StartNew();

        try
        {
            if (!process.Start())
                return Failure("The version probe process could not be started.", stopwatch.Elapsed);

            var standardOutputTask = process.StandardOutput.ReadToEndAsync();
            var standardErrorTask = process.StandardError.ReadToEndAsync();

            using var timeoutSource = new CancellationTokenSource(definition.Timeout);
            using var linkedSource = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                timeoutSource.Token);

            try
            {
                await process.WaitForExitAsync(linkedSource.Token);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                TryKill(process);
                throw;
            }
            catch (OperationCanceledException) when (timeoutSource.IsCancellationRequested)
            {
                TryKill(process);
                await process.WaitForExitAsync(CancellationToken.None);
                var timedOutOutput = await standardOutputTask;
                var timedOutError = await standardErrorTask;
                stopwatch.Stop();

                return new ToolVersionProbeResult(
                    ToolVersionProbeStatus.TimedOut,
                    null,
                    timedOutOutput,
                    timedOutError,
                    stopwatch.Elapsed,
                    $"Version probe exceeded the {definition.Timeout.TotalMilliseconds:0} ms timeout.");
            }

            var output = await standardOutputTask;
            var error = await standardErrorTask;
            stopwatch.Stop();

            return new ToolVersionProbeResult(
                process.ExitCode == 0 ? ToolVersionProbeStatus.Succeeded : ToolVersionProbeStatus.Failed,
                process.ExitCode,
                output.Trim(),
                error.Trim(),
                stopwatch.Elapsed,
                process.ExitCode == 0
                    ? "Version command completed successfully."
                    : $"Version command exited with code {process.ExitCode}.");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (
            exception is Win32Exception or InvalidOperationException or ArgumentException or IOException)
        {
            stopwatch.Stop();
            return Failure($"Could not run version command: {exception.Message}", stopwatch.Elapsed);
        }
    }

    private static void TryKill(Process process)
    {
        try
        {
            if (!process.HasExited)
                process.Kill(entireProcessTree: true);
        }
        catch (InvalidOperationException)
        {
            // The process exited between the state check and Kill.
        }
        catch (Win32Exception)
        {
            // Preserve the probe result; the process may already be terminating.
        }
    }

    private static ToolVersionProbeResult Failure(string message, TimeSpan? duration = null) =>
        new(
            ToolVersionProbeStatus.Failed,
            null,
            string.Empty,
            string.Empty,
            duration ?? TimeSpan.Zero,
            message);
}
