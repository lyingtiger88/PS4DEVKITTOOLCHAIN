using Studio.Application.Platforms.Services;
using Studio.Core.Platforms.Contracts;
using Studio.Core.Platforms.Models;
using Studio.Core.Platforms.Registry;

namespace Studio.Core.Tests;

public class PlatformCatalogTests
{
    private sealed class TestPlatformProvider : IPlatformProvider
    {
        public PlatformDescriptor Descriptor { get; } = new(
            Id: "test-platform",
            Name: "Test Platform",
            Manufacturer: "Test",
            Description: "Test provider.",
            Readiness: PlatformReadiness.Experimental,
            Capabilities: []
        );
    }

    [Fact]
    public void GetAll_ShouldReturnPlatformDescriptors()
    {
        var registry = new PlatformRegistry();
        var provider = new TestPlatformProvider();
        registry.Register(provider);

        var catalog = new PlatformCatalog(registry);

        var platforms = catalog.GetAll();

        var descriptor = Assert.Single(platforms);
        Assert.Equal("test-platform", descriptor.Id);
        Assert.Equal("Test Platform", descriptor.Name);
    }

    [Fact]
    public void Constructor_ShouldRejectNullRegistry()
    {
        Assert.Throws<ArgumentNullException>(
            () => new PlatformCatalog(null!));
    }
}
