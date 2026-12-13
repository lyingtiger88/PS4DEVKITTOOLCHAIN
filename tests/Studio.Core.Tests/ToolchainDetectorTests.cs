using Studio.Application.Toolchains.Models;
using Studio.Infrastructure.Toolchains;

namespace Studio.Core.Tests;

public class ToolchainDetectorTests
{
    [Fact]
    public async Task DetectAsync_ShouldFindExecutableInConfiguredPath()
    {
        var directory = CreateTemporaryDirectory();

        try
        {
            var executableName = OperatingSystem.IsWindows() ? "sample-tool.exe" : "sample-tool";
            var executablePath = Path.Combine(directory, executableName);
            await File.WriteAllTextAsync(executablePath, string.Empty);

            var detector = new PathToolchainDetector(directory);
            var tools = new[]
            {
                new ToolDefinition("sample", "Sample Tool", ["sample-tool"])
            };

            var results = await detector.DetectAsync(tools);

            var result = Assert.Single(results);
            Assert.True(result.IsFound);
            Assert.NotNull(result.ExecutablePath);
            Assert.True(
                string.Equals(
                    Path.GetFullPath(executablePath),
                    Path.GetFullPath(result.ExecutablePath),
                    OperatingSystem.IsWindows()
                        ? StringComparison.OrdinalIgnoreCase
                        : StringComparison.Ordinal));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task DetectAsync_ShouldReportMissingExecutable()
    {
        var detector = new PathToolchainDetector(string.Empty);
        var tools = new[]
        {
            new ToolDefinition("missing", "Missing Tool", ["does-not-exist"])
        };

        var results = await detector.DetectAsync(tools);

        var result = Assert.Single(results);
        Assert.False(result.IsFound);
        Assert.Null(result.ExecutablePath);
    }

    [Fact]
    public async Task DetectAsync_ShouldRejectNullToolCollection()
    {
        var detector = new PathToolchainDetector(string.Empty);

        await Assert.ThrowsAsync<ArgumentNullException>(
            () => detector.DetectAsync(null!));
    }


    [Fact]
    public async Task DetectAsync_ShouldFindExecutableInAdditionalSearchDirectory()
    {
        var directory = CreateTemporaryDirectory();

        try
        {
            var executableName = OperatingSystem.IsWindows() ? "custom-tool.exe" : "custom-tool";
            var executablePath = Path.Combine(directory, executableName);
            await File.WriteAllTextAsync(executablePath, string.Empty);

            var detector = new PathToolchainDetector(
                string.Empty,
                new[] { directory });
            var tools = new[]
            {
                new ToolDefinition("custom", "Custom Tool", ["custom-tool"])
            };

            var result = Assert.Single(await detector.DetectAsync(tools));

            Assert.True(result.IsFound);
            Assert.Equal("Custom search location", result.DiscoverySource);
            Assert.True(
                string.Equals(
                    Path.GetFullPath(executablePath),
                    Path.GetFullPath(result.ExecutablePath!),
                    OperatingSystem.IsWindows()
                        ? StringComparison.OrdinalIgnoreCase
                        : StringComparison.Ordinal));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task DetectAsync_ShouldReportPathAsDiscoverySource()
    {
        var directory = CreateTemporaryDirectory();

        try
        {
            var executableName = OperatingSystem.IsWindows() ? "path-tool.exe" : "path-tool";
            await File.WriteAllTextAsync(Path.Combine(directory, executableName), string.Empty);

            var detector = new PathToolchainDetector(directory);
            var result = Assert.Single(await detector.DetectAsync(new[]
            {
                new ToolDefinition("path", "Path Tool", ["path-tool"])
            }));

            Assert.Equal("PATH", result.DiscoverySource);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }


    [Fact]
    public async Task DetectAsync_ShouldUsePersistedCustomSearchPaths()
    {
        var root = CreateTemporaryDirectory();
        var toolsDirectory = Directory.CreateDirectory(Path.Combine(root, "custom-tools")).FullName;
        var settingsFile = Path.Combine(root, "settings.json");

        try
        {
            var executableName = OperatingSystem.IsWindows() ? "persisted-tool.exe" : "persisted-tool";
            var executablePath = Path.Combine(toolsDirectory, executableName);
            await File.WriteAllTextAsync(executablePath, string.Empty);

            var store = new JsonToolchainSearchPathStore(settingsFile);
            await store.AddPathAsync(toolsDirectory);

            var detector = new PathToolchainDetector(store);
            var result = Assert.Single(await detector.DetectAsync(new[]
            {
                new ToolDefinition("persisted", "Persisted Tool", ["persisted-tool"])
            }));

            Assert.True(result.IsFound);
            Assert.Equal("Custom search location", result.DiscoverySource);
            Assert.True(File.Exists(result.ExecutablePath));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static string CreateTemporaryDirectory()
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            $"studio-toolchain-test-{Guid.NewGuid():N}");

        Directory.CreateDirectory(directory);
        return directory;
    }
}
