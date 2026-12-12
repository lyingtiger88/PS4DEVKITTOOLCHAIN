using Studio.Application.Platforms.Contracts;
using Studio.Core.Platforms.Models;
using Studio.Core.Platforms.Registry;

namespace Studio.Application.Platforms.Services;

public sealed class PlatformCatalog : IPlatformCatalog
{
    private readonly PlatformRegistry _registry;

    public PlatformCatalog(PlatformRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        _registry = registry;
    }

    public IReadOnlyList<PlatformDescriptor> GetAll()
    {
        return _registry
            .GetAll()
            .Select(provider => provider.Descriptor)
            .ToArray();
    }
}
