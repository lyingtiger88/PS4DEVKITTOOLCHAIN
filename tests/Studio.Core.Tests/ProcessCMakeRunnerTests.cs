using Studio.Application.Builds.Models;
using Studio.Infrastructure.Builds;

namespace Studio.Core.Tests;

public sealed class ProcessCMakeRunnerTests
{
    [Fact]
    public async Task RunAsync_WhenExecutableDoesNotExist_ThrowsFileNotFoundException()
    {
        var runner = new ProcessCMakeRunner();
        var command = new CMakeProcessCommand(
            Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")),
            [],
            Path.GetTempPath());

        await Assert.ThrowsAsync<FileNotFoundException>(() =>
            runner.RunAsync(command, BuildProcessPhase.Configure));
    }

    [Fact]
    public async Task RunAsync_WhenWorkingDirectoryDoesNotExist_ThrowsDirectoryNotFoundException()
    {
        var runner = new ProcessCMakeRunner();
        var executable = Environment.ProcessPath!;
        var missingDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var command = new CMakeProcessCommand(executable, [], missingDirectory);

        await Assert.ThrowsAsync<DirectoryNotFoundException>(() =>
            runner.RunAsync(command, BuildProcessPhase.Configure));
    }

    [Fact]
    public async Task RunAsync_WhenExecutablePathIsRelative_ThrowsArgumentException()
    {
        var runner = new ProcessCMakeRunner();
        var command = new CMakeProcessCommand(
            "cmake",
            [],
            Path.GetTempPath());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            runner.RunAsync(command, BuildProcessPhase.Configure));
    }
}
