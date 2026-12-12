using System.Linq;
using Studio.Core.Platforms.Models;

namespace Studio.App.ViewModels;

public sealed class PlatformItemViewModel
{
    public string Name { get; }
    public string Manufacturer { get; }
    public string Description { get; }
    public string ReadinessText { get; }
    public string CapabilitiesText { get; }

    public PlatformItemViewModel(PlatformDescriptor descriptor)
    {
        Name = descriptor.Name;
        Manufacturer = descriptor.Manufacturer;
        Description = descriptor.Description;

        ReadinessText = descriptor.Readiness switch
        {
            PlatformReadiness.Experimental => "Experimental",
            PlatformReadiness.DevelopmentReady => "Development Ready",
            PlatformReadiness.ReleaseReady => "Release Ready",
            _ => "Unknown"
        };

        CapabilitiesText = string.Join(
            " • ",
            descriptor.Capabilities.Select(capability => capability switch
            {
                PlatformCapability.SourceInspection => "Source Inspection",
                PlatformCapability.HostBuild => "Host Build",
                PlatformCapability.TargetBuild => "Target Build",
                PlatformCapability.Deployment => "Deployment",
                PlatformCapability.Debugging => "Debugging",
                PlatformCapability.Packaging => "Packaging",
                _ => capability.ToString()
            })
        );
    }
}
