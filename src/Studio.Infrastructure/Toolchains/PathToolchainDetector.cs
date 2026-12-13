using Studio.Application.Toolchains.Contracts;
using Studio.Application.Toolchains.Models;

namespace Studio.Infrastructure.Toolchains;

/// <summary>
/// Locates tool executables in PATH without launching them.
/// This is discovery only; it does not validate versions or platform readiness.
/// </summary>
public sealed class PathToolchainDetector : IToolchainDetector
{
    private readonly string _path;
    private readonly string[] _windowsExtensions;

    public PathToolchainDetector()
        : this(Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
    {
    }

    public PathToolchainDetector(string path)
    {
        _path = path ?? string.Empty;
        _windowsExtensions = OperatingSystem.IsWindows()
            ? (Environment.GetEnvironmentVariable("PATHEXT") ?? ".COM;.EXE;.BAT;.CMD")
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            : [];
    }

    public Task<IReadOnlyList<ToolDetectionResult>> DetectAsync(
        IReadOnlyCollection<ToolDefinition> tools,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tools);

        var directories = _path
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(Directory.Exists)
            .Distinct(OperatingSystem.IsWindows()
                ? StringComparer.OrdinalIgnoreCase
                : StringComparer.Ordinal)
            .ToArray();

        var results = new List<ToolDetectionResult>(tools.Count);

        foreach (var tool in tools)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(tool);

            if (string.IsNullOrWhiteSpace(tool.Id))
                throw new ArgumentException("Tool ID cannot be empty.", nameof(tools));

            if (string.IsNullOrWhiteSpace(tool.DisplayName))
                throw new ArgumentException("Tool display name cannot be empty.", nameof(tools));

            var executablePath = FindExecutable(tool, directories);

            results.Add(executablePath is null
                ? new ToolDetectionResult(
                    tool.Id,
                    tool.DisplayName,
                    false,
                    null,
                    "Executable was not found in PATH.")
                : new ToolDetectionResult(
                    tool.Id,
                    tool.DisplayName,
                    true,
                    executablePath,
                    "Executable found in PATH."));
        }

        return Task.FromResult<IReadOnlyList<ToolDetectionResult>>(results);
    }

    private string? FindExecutable(ToolDefinition tool, IEnumerable<string> directories)
    {
        foreach (var directory in directories)
        {
            foreach (var executableName in tool.ExecutableNames)
            {
                if (string.IsNullOrWhiteSpace(executableName))
                    continue;

                foreach (var candidateName in GetCandidateNames(executableName))
                {
                    var candidatePath = Path.Combine(directory, candidateName);

                    if (File.Exists(candidatePath))
                        return candidatePath;
                }
            }
        }

        return null;
    }

    private IEnumerable<string> GetCandidateNames(string executableName)
    {
        if (!OperatingSystem.IsWindows() || !string.IsNullOrEmpty(Path.GetExtension(executableName)))
        {
            yield return executableName;
            yield break;
        }

        foreach (var extension in _windowsExtensions)
            yield return executableName + extension;
    }
}
