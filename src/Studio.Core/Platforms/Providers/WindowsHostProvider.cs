using Studio.Core.Platforms.Contracts;
using Studio.Core.Platforms.Models;

namespace Studio.Core.Platforms.Providers;

public sealed class WindowsHostProvider : IPlatformProvider
{
    public PlatformDescriptor Descriptor { get; } = new(
        Id: "windows-host",
        Name: "Windows Host",
        Manufacturer: "Microsoft",
        Description: "Development host environment for running and testing Studio tools.",
        Readiness: PlatformReadiness.DevelopmentReady,
        Capabilities:
        [
            PlatformCapability.HostBuild,
            PlatformCapability.Debugging
        ]
    );
}