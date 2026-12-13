using System.ComponentModel;
using System.Diagnostics;
using Studio.Application.Builds.Contracts;
using Studio.Application.Builds.Models;

namespace Studio.Infrastructure.Builds;

/// <summary>
/// Executes CMake commands directly and drains stdout/stderr concurrently.
/// Builds have no arbitrary duration timeout; cancellation requests process-tree termination.
/// </summary>
public sealed class ProcessCMakeRunner : ICMakeProcessRunner
{
    private static readonly TimeSpan TerminationWait = TimeSpan.FromSeconds(2);

    public async Task<BuildProcessResult> RunAsync(
        CMakeProcessCommand command,
        BuildProcessPhase phase,
        Action<BuildLogEntry>? onOutput = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(command.Arguments);

        if (string.IsNullOrWhiteSpace(command.ExecutablePath) ||
            !Path.IsPathFullyQualified(command.ExecutablePath))
        {
            throw new ArgumentException("Executable path must be an absolute path.", nameof(command));
        }

        if (!File.Exists(command.ExecutablePath))
            throw new FileNotFoundException("Build executable was not found.", command.ExecutablePath);

        if (string.IsNullOrWhiteSpace(command.WorkingDirectory) ||
            !Directory.Exists(command.WorkingDirectory))
        {
            throw new DirectoryNotFoundException(
                $"Working directory does not exist: {command.WorkingDirectory}");
        }

        if (command.Arguments.Any(argument => argument is null))
            throw new ArgumentException("Process arguments cannot contain null values.", nameof(command));

        cancellationToken.ThrowIfCancellationRequested();

        var startInfo = new ProcessStartInfo
        {
            FileName = command.ExecutablePath,
            WorkingDirectory = command.WorkingDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        foreach (var argument in command.Arguments)
            startInfo.ArgumentList.Add(argument);

        using var process = new Process { StartInfo = startInfo };

        if (!process.Start())
            throw new InvalidOperationException("The build process could not be started.");

        var stdoutTask = PumpOutputAsync(
            process.StandardOutput,
            BuildOutputStream.StandardOutput,
            phase,
            onOutput);
        var stderrTask = PumpOutputAsync(
            process.StandardError,
            BuildOutputStream.StandardError,
            phase,
            onOutput);

        try
        {
            await process.WaitForExitAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            TryKillProcessTree(process);
            await WaitForTerminationAsync(process);
            await WaitForOutputPumpsAsync(stdoutTask, stderrTask);
            throw;
        }

        await Task.WhenAll(stdoutTask, stderrTask);
        return new BuildProcessResult(process.ExitCode);
    }

    private static async Task PumpOutputAsync(
        StreamReader reader,
        BuildOutputStream outputStream,
        BuildProcessPhase phase,
        Action<BuildLogEntry>? onOutput)
    {
        try
        {
            while (await reader.ReadLineAsync() is { } line)
            {
                try
                {
                    onOutput?.Invoke(new BuildLogEntry(
                        DateTimeOffset.UtcNow,
                        phase,
                        outputStream,
                        line));
                }
                catch
                {
                    // A UI/log observer must not interrupt or deadlock the build process.
                }
            }
        }
        catch (IOException)
        {
            // The process may have been terminated while its redirected stream was closing.
        }
        catch (ObjectDisposedException)
        {
            // The process wrapper was disposed after bounded cancellation handling.
        }
    }

    private static void TryKillProcessTree(Process process)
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
            // The operating system rejected termination; the wait below remains bounded.
        }
    }

    private static async Task WaitForTerminationAsync(Process process)
    {
        try
        {
            await process.WaitForExitAsync().WaitAsync(TerminationWait);
        }
        catch (TimeoutException)
        {
            // Never wait indefinitely if process-tree termination cannot be confirmed.
        }
        catch (InvalidOperationException)
        {
            // Process state is no longer available.
        }
    }

    private static async Task WaitForOutputPumpsAsync(
        Task stdoutTask,
        Task stderrTask)
    {
        try
        {
            await Task.WhenAll(stdoutTask, stderrTask).WaitAsync(TerminationWait);
        }
        catch (TimeoutException)
        {
            // Process disposal closes redirected streams if descendants keep them open.
        }
    }
}
