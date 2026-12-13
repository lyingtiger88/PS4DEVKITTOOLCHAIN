using Studio.Application.Toolchains.Contracts;
using Studio.Application.Toolchains.Models;
using Studio.Application.Toolchains.Services;

namespace Studio.Core.Tests;

public sealed class ToolchainInspectionServiceTests
{
    [Fact]
    public async Task InspectAsync_ProbesOnlyDiscoveredExecutables()
    {
        var tool = new ToolDefinition(
            "git",
            "Git",
            ["git"],
            ["--version"],
            TimeSpan.FromSeconds(3));

        var detector = new FakeToolchainDetector(
        [
            new ToolDetectionResult(
                "git",
                "Git",
                true,
                "/usr/bin/git",
                "Executable found in PATH."),
            new ToolDetectionResult(
                "cmake",
                "CMake",
                false,
                null,
                "Executable was not found in PATH.")
        ]);

        var probe = new FakeToolVersionProbe();
        var service = new ToolchainInspectionService(
            new FakeToolCatalog([tool]),
            detector,
            probe);

        var results = await service.InspectAsync();

        Assert.Equal(2, results.Count);
        Assert.Single(probe.Definitions);
        Assert.Equal("/usr/bin/git", probe.Definitions[0].ExecutablePath);
        Assert.Equal(new[] { "--version" }, probe.Definitions[0].Arguments);
        Assert.Equal(TimeSpan.FromSeconds(3), probe.Definitions[0].Timeout);
        Assert.NotNull(results[0].VersionProbe);
        Assert.Null(results[1].VersionProbe);
    }

    [Fact]
    public async Task DefaultToolCatalog_ContainsExpectedDevelopmentTools()
    {
        var catalog = new DefaultToolCatalog();

        var tools = catalog.GetAll();

        Assert.Equal(
            new[] { "git", "dotnet", "cmake", "ninja", "clang" },
            tools.Select(tool => tool.Id));
        Assert.All(tools, tool => Assert.Equal(new[] { "--version" }, tool.VersionArguments));
        Assert.All(tools, tool => Assert.Equal(TimeSpan.FromSeconds(5), tool.VersionTimeout));
    }

    private sealed class FakeToolCatalog(IReadOnlyList<ToolDefinition> tools) : IToolCatalog
    {
        public IReadOnlyList<ToolDefinition> GetAll() => tools;
    }

    private sealed class FakeToolchainDetector(
        IReadOnlyList<ToolDetectionResult> results) : IToolchainDetector
    {
        public Task<IReadOnlyList<ToolDetectionResult>> DetectAsync(
            IReadOnlyCollection<ToolDefinition> tools,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(results);
        }
    }

    private sealed class FakeToolVersionProbe : IToolVersionProbe
    {
        public List<ToolVersionProbeDefinition> Definitions { get; } = [];

        public Task<ToolVersionProbeResult> ProbeAsync(
            ToolVersionProbeDefinition definition,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Definitions.Add(definition);

            return Task.FromResult(new ToolVersionProbeResult(
                ToolVersionProbeStatus.Succeeded,
                0,
                "git version 2.0.0",
                string.Empty,
                TimeSpan.FromMilliseconds(10),
                "Version command completed successfully."));
        }
    }
}
