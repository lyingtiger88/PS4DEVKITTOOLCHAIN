using Studio.Application.Toolchains.Contracts;
using Studio.Application.Toolchains.Models;

namespace Studio.Infrastructure.Toolchains;

/// <summary>
/// Locates tool executables in PATH, bounded well-known install directories,
/// and explicitly configured additional directories. It never scans whole drives.
/// </summary>
public sealed class PathToolchainDetector : IToolchainDetector
{
    private readonly string _path;
    private readonly string[] _windowsExtensions;
    private readonly string[] _additionalSearchDirectories;
    private readonly IToolchainSearchPathStore? _searchPathStore;

    public PathToolchainDetector(IToolchainSearchPathStore searchPathStore)
    {
        _searchPathStore = searchPathStore ?? throw new ArgumentNullException(nameof(searchPathStore));
        _path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        _additionalSearchDirectories = [];
        _windowsExtensions = GetWindowsExtensions();
    }

    public PathToolchainDetector()
        : this(Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
    {
    }

    public PathToolchainDetector(
        string path,
        IEnumerable<string>? additionalSearchDirectories = null)
    {
        _path = path ?? string.Empty;
        _additionalSearchDirectories = (additionalSearchDirectories ?? [])
            .Where(directory => !string.IsNullOrWhiteSpace(directory))
            .Select(Environment.ExpandEnvironmentVariables)
            .Select(Path.GetFullPath)
            .Distinct(PathComparer)
            .ToArray();

        _windowsExtensions = GetWindowsExtensions();
    }

    public async Task<IReadOnlyList<ToolDetectionResult>> DetectAsync(
        IReadOnlyCollection<ToolDefinition> tools,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tools);

        var pathDirectories = SplitDirectories(_path);
        IReadOnlyList<string> savedDirectories = _searchPathStore is null
            ? Array.Empty<string>()
            : await _searchPathStore.GetPathsAsync(cancellationToken);
        var additionalDirectories = _additionalSearchDirectories
            .Concat(savedDirectories)
            .Where(Directory.Exists)
            .Distinct(PathComparer)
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

            var pathMatch = FindExecutable(tool, pathDirectories);
            if (pathMatch is not null)
            {
                results.Add(new ToolDetectionResult(
                    tool.Id, tool.DisplayName, true, pathMatch,
                    "Executable found in PATH.", "PATH"));
                continue;
            }

            var knownDirectories = GetKnownInstallDirectories(tool.Id);
            var searchDirectories = knownDirectories
                .Concat(additionalDirectories)
                .Where(Directory.Exists)
                .Distinct(PathComparer)
                .ToArray();

            var fallbackMatch = FindExecutable(tool, searchDirectories);
            if (fallbackMatch is not null)
            {
                var source = knownDirectories.Any(directory =>
                    IsSameDirectory(directory, Path.GetDirectoryName(fallbackMatch)!))
                    ? "Known install location"
                    : "Custom search location";

                results.Add(new ToolDetectionResult(
                    tool.Id, tool.DisplayName, true, fallbackMatch,
                    $"Executable found in {source.ToLowerInvariant()}.", source));
            }
            else
            {
                results.Add(new ToolDetectionResult(
                    tool.Id, tool.DisplayName, false, null,
                    "Executable was not found in PATH or known install locations.",
                    "Not found"));
            }
        }

        return results;
    }


    private static string[] GetWindowsExtensions() =>
        OperatingSystem.IsWindows()
            ? (Environment.GetEnvironmentVariable("PATHEXT") ?? ".COM;.EXE;.BAT;.CMD")
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            : [];

    private static StringComparer PathComparer =>
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    private static IEnumerable<string> SplitDirectories(string value) =>
        value.Split(Path.PathSeparator,
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(Environment.ExpandEnvironmentVariables)
            .Where(Directory.Exists)
            .Distinct(PathComparer);

    private static IEnumerable<string> GetKnownInstallDirectories(string toolId)
    {
        if (!OperatingSystem.IsWindows())
            return [];

        var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        var directories = new List<string>
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "chocolatey", "bin"),
            Path.Combine(userProfile, "scoop", "shims"),
            Path.Combine(localAppData, "Microsoft", "WinGet", "Links")
        };

        switch (toolId.ToLowerInvariant())
        {
            case "ninja":
                directories.AddRange([
                    Path.Combine(programFiles, "Ninja"),
                    Path.Combine(programFilesX86, "Ninja"),
                    Path.Combine(localAppData, "Programs", "Ninja"),
                    Path.Combine(localAppData, "Microsoft", "WinGet", "Packages")
                ]);
                break;
            case "cmake":
                directories.AddRange([
                    Path.Combine(programFiles, "CMake", "bin"),
                    Path.Combine(programFilesX86, "CMake", "bin"),
                    Path.Combine(localAppData, "Programs", "CMake", "bin")
                ]);
                break;
            case "clang":
                directories.AddRange([
                    Path.Combine(programFiles, "LLVM", "bin"),
                    Path.Combine(programFilesX86, "LLVM", "bin"),
                    Path.Combine(localAppData, "Programs", "LLVM", "bin")
                ]);
                break;
            case "git":
                directories.AddRange([
                    Path.Combine(programFiles, "Git", "cmd"),
                    Path.Combine(programFiles, "Git", "bin"),
                    Path.Combine(programFilesX86, "Git", "cmd"),
                    Path.Combine(programFilesX86, "Git", "bin"),
                    Path.Combine(localAppData, "Programs", "Git", "cmd")
                ]);
                break;
            case "dotnet":
                directories.Add(Path.Combine(programFiles, "dotnet"));
                directories.Add(Path.Combine(programFilesX86, "dotnet"));
                break;
        }

        return directories.Where(path => !string.IsNullOrWhiteSpace(path))
            .Distinct(PathComparer);
    }

    private static bool IsSameDirectory(string first, string second) =>
        string.Equals(
            Path.GetFullPath(first).TrimEnd(Path.DirectorySeparatorChar),
            Path.GetFullPath(second).TrimEnd(Path.DirectorySeparatorChar),
            OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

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
                        return Path.GetFullPath(candidatePath);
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
