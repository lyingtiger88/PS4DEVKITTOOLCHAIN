using Studio.Core.Platforms.Contracts;

namespace Studio.Core.Platforms.Registry;

public sealed class PlatformRegistry
{
    private readonly Dictionary<string, IPlatformProvider> _providers =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly object _lock = new();

    public void Register(IPlatformProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);

        var descriptor = provider.Descriptor;

        if (descriptor is null)
            throw new ArgumentException(
                "Provider descriptor cannot be null.",
                nameof(provider));

        if (string.IsNullOrWhiteSpace(descriptor.Id))
            throw new ArgumentException(
                "Platform ID cannot be empty.",
                nameof(provider));

        lock (_lock)
        {
            if (_providers.ContainsKey(descriptor.Id))
            {
                throw new InvalidOperationException(
                    $"Platform '{descriptor.Id}' is already registered.");
            }

            _providers.Add(descriptor.Id, provider);
        }
    }

    public bool Unregister(string platformId)
    {
        if (string.IsNullOrWhiteSpace(platformId))
            return false;

        lock (_lock)
        {
            return _providers.Remove(platformId);
        }
    }

    public bool TryGet(
        string platformId,
        out IPlatformProvider? provider)
    {
        lock (_lock)
        {
            return _providers.TryGetValue(platformId, out provider);
        }
    }

    public IReadOnlyList<IPlatformProvider> GetAll()
    {
        lock (_lock)
        {
            return _providers.Values.ToArray();
        }
    }

    public int Count
    {
        get
        {
            lock (_lock)
            {
                return _providers.Count;
            }
        }
    }
}
