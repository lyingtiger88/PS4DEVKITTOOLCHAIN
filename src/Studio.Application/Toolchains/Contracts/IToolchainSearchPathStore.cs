namespace Studio.Application.Toolchains.Contracts;

/// <summary>
/// Persists user-configured directories that may contain development tool executables.
/// </summary>
public interface IToolchainSearchPathStore
{
    Task<IReadOnlyList<string>> GetPathsAsync(CancellationToken cancellationToken = default);
    Task AddPathAsync(string path, CancellationToken cancellationToken = default);
    Task RemovePathAsync(string path, CancellationToken cancellationToken = default);
}
