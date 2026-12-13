using Studio.Infrastructure.Toolchains;

namespace Studio.Core.Tests;

public class JsonToolchainSearchPathStoreTests
{
    [Fact]
    public async Task AddPathAsync_ShouldPersistPathAcrossInstances()
    {
        var root = CreateTemporaryDirectory();
        var searchDirectory = Directory.CreateDirectory(Path.Combine(root, "tools")).FullName;
        var settingsFile = Path.Combine(root, "settings", "toolchain-paths.json");

        try
        {
            var firstStore = new JsonToolchainSearchPathStore(settingsFile);
            await firstStore.AddPathAsync(searchDirectory);

            var secondStore = new JsonToolchainSearchPathStore(settingsFile);
            var paths = await secondStore.GetPathsAsync();

            var savedPath = Assert.Single(paths);
            Assert.Equal(
                Path.GetFullPath(searchDirectory),
                Path.GetFullPath(savedPath),
                OperatingSystem.IsWindows()
                    ? StringComparer.OrdinalIgnoreCase
                    : StringComparer.Ordinal);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task AddPathAsync_ShouldNotStoreDuplicates()
    {
        var root = CreateTemporaryDirectory();
        var settingsFile = Path.Combine(root, "paths.json");

        try
        {
            var store = new JsonToolchainSearchPathStore(settingsFile);
            await store.AddPathAsync(root);
            await store.AddPathAsync(root);

            Assert.Single(await store.GetPathsAsync());
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task AddPathAsync_ShouldRejectMissingDirectory()
    {
        var root = CreateTemporaryDirectory();

        try
        {
            var store = new JsonToolchainSearchPathStore(Path.Combine(root, "paths.json"));
            var missingDirectory = Path.Combine(root, "does-not-exist");

            await Assert.ThrowsAsync<DirectoryNotFoundException>(
                () => store.AddPathAsync(missingDirectory));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task RemovePathAsync_ShouldRemoveSavedPath()
    {
        var root = CreateTemporaryDirectory();
        var settingsFile = Path.Combine(root, "paths.json");

        try
        {
            var store = new JsonToolchainSearchPathStore(settingsFile);
            await store.AddPathAsync(root);
            await store.RemovePathAsync(root);

            Assert.Empty(await store.GetPathsAsync());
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
            $"studio-search-path-test-{Guid.NewGuid():N}");

        Directory.CreateDirectory(directory);
        return directory;
    }
}
