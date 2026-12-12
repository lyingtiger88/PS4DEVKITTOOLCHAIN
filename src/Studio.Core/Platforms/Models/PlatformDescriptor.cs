namespace Studio.Core.Platforms.Models;

public sealed record PlatformDescriptor(
    string Id,
    string Name,
    string Manufacturer,
    string Description,
    PlatformReadiness Readiness,
    IReadOnlyList<PlatformCapability> Capabilities
);
