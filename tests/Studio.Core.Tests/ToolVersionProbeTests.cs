using Studio.Application.Toolchains.Models;
using Studio.Infrastructure.Toolchains;

namespace Studio.Core.Tests;

public class ToolVersionProbeTests
{
    private readonly ProcessToolVersionProbe _probe = new();

    [Fact]
    public async Task ProbeAsync_ShouldCaptureVersionOutput()
    {
        var definition = CreateEchoDefinition();

        var result = await _probe.ProbeAsync(definition);

        Assert.Equal(ToolVersionProbeStatus.Succeeded, result.Status);
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("1.2.3", result.StandardOutput);
    }

    [Fact]
    public async Task ProbeAsync_ShouldReturnFailedForMissingExecutable()
    {
        var definition = new ToolVersionProbeDefinition(
            Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "missing-tool.exe"),
            ["--version"],
            TimeSpan.FromSeconds(2));

        var result = await _probe.ProbeAsync(definition);

        Assert.Equal(ToolVersionProbeStatus.Failed, result.Status);
        Assert.Contains("does not exist", result.Message);
    }

    [Fact]
    public async Task ProbeAsync_ShouldRejectRelativeExecutablePath()
    {
        var definition = new ToolVersionProbeDefinition(
            "dotnet",
            ["--version"],
            TimeSpan.FromSeconds(2));

        var result = await _probe.ProbeAsync(definition);

        Assert.Equal(ToolVersionProbeStatus.Failed, result.Status);
        Assert.Contains("absolute path", result.Message);
    }

    [Fact]
    public async Task ProbeAsync_ShouldStopAProcessThatExceedsTimeout()
    {
        var definition = CreateSleepDefinition();

        var result = await _probe.ProbeAsync(definition);

        Assert.Equal(ToolVersionProbeStatus.TimedOut, result.Status);
        Assert.Null(result.ExitCode);
        Assert.Contains("timeout", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    private static ToolVersionProbeDefinition CreateEchoDefinition()
    {
        if (OperatingSystem.IsWindows())
        {
            var executable = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.System),
                "cmd.exe");

            return new ToolVersionProbeDefinition(
                executable,
                ["/c", "echo 1.2.3"],
                TimeSpan.FromSeconds(3));
        }

        var echoPath = File.Exists("/usr/bin/echo") ? "/usr/bin/echo" : "/bin/echo";
        return new ToolVersionProbeDefinition(
            echoPath,
            ["1.2.3"],
            TimeSpan.FromSeconds(3));
    }

    private static ToolVersionProbeDefinition CreateSleepDefinition()
    {
        if (OperatingSystem.IsWindows())
        {
            var executable = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.System),
                "cmd.exe");

            return new ToolVersionProbeDefinition(
                executable,
                ["/c", "ping -n 6 127.0.0.1 > nul"],
                TimeSpan.FromMilliseconds(200));
        }

        var sleepPath = File.Exists("/usr/bin/sleep") ? "/usr/bin/sleep" : "/bin/sleep";
        return new ToolVersionProbeDefinition(
            sleepPath,
            ["5"],
            TimeSpan.FromMilliseconds(200));
    }
}
