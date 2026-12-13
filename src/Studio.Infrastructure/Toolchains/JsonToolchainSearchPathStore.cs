using System.Text.Json;
using Studio.Application.Toolchains.Contracts;

namespace Studio.Infrastructure.Toolchains;

/// <summary>
/// Stores custom tool search directories in the current user's local application data.
/// </summary>
public sealed class JsonToolchainSearchPathStore : IToolchainSearchPathStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public JsonToolchainSearchPathStore()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PS4DevKitStudio",
            "toolchain-search-paths.json"))
    {
    }

    public JsonToolchainSearchPathStore(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        _filePath = Path.GetFullPath(filePath);
    }

    public async Task<IReadOnlyList<string>> GetPathsAsync(
        CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            return await ReadPathsAsync(cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task AddPathAsync(
        string path,
        CancellationToken cancellationToken = default)
    {
        var normalizedPath = NormalizeAndValidate(path);

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var paths = (await ReadPathsAsync(cancellationToken)).ToList();
            if (paths.Contains(normalizedPath, PathComparer))
                return;

            paths.Add(normalizedPath);
            await WritePathsAsync(paths, cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task RemovePathAsync(
        string path,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var normalizedPath = Path.GetFullPath(
            Environment.ExpandEnvironmentVariables(path.Trim()));

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var paths = (await ReadPathsAsync(cancellationToken)).ToList();
            var existing = paths.FirstOrDefault(
                candidate => PathComparer.Equals(candidate, normalizedPath));

            if (existing is null)
                return;

            paths.Remove(existing);
            await WritePathsAsync(paths, cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    private static string NormalizeAndValidate(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var normalized = Path.GetFullPath(
            Environment.ExpandEnvironmentVariables(path.Trim()));

        if (!Directory.Exists(normalized))
            throw new DirectoryNotFoundException(
                $"The selected search directory does not exist: {normalized}");

        return normalized;
    }

    private async Task<IReadOnlyList<string>> ReadPathsAsync(
        CancellationToken cancellationToken)
    {
        if (!File.Exists(_filePath))
            return [];

        await using var stream = new FileStream(
            _filePath, FileMode.Open, FileAccess.Read, FileShare.Read,
            4096, FileOptions.Asynchronous);

        var paths = await JsonSerializer.DeserializeAsync<List<string>>(
            stream, JsonOptions, cancellationToken) ?? [];

        return paths
            .Where(path => !string.IsNullOrWhiteSpace(path))
            .Select(path => Path.GetFullPath(path))
            .Distinct(PathComparer)
            .ToArray();
    }

    private async Task WritePathsAsync(
        IReadOnlyCollection<string> paths,
        CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(_filePath)!;
        Directory.CreateDirectory(directory);

        var temporaryPath = _filePath + ".tmp";
        try
        {
            await using (var stream = new FileStream(
                temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None,
                4096, FileOptions.Asynchronous))
            {
                await JsonSerializer.SerializeAsync(
                    stream, paths, JsonOptions, cancellationToken);
                await stream.FlushAsync(cancellationToken);
            }

            File.Move(temporaryPath, _filePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    private static StringComparer PathComparer =>
        OperatingSystem.IsWindows()
            ? StringComparer.OrdinalIgnoreCase
            : StringComparer.Ordinal;
}
