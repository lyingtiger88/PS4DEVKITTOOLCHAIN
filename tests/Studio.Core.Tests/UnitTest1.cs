using Studio.Core.Platforms.Contracts;
using Studio.Core.Platforms.Models;
using Studio.Core.Platforms.Registry;

namespace Studio.Core.Tests;

public class PlatformRegistryTests
{
    private sealed class TestPlatformProvider : IPlatformProvider
    {
        public PlatformDescriptor Descriptor { get; }

        public TestPlatformProvider(string id)
        {
            Descriptor = new PlatformDescriptor(
                Id: id,
                Name: "Test Platform",
                Manufacturer: "Test Manufacturer",
                Description: "Provider used for automated tests.",
                Readiness: PlatformReadiness.Experimental,
                Capabilities: []
            );
        }
    }

    [Fact]
    public void Register_ShouldIncreaseCount()
    {
        var registry = new PlatformRegistry();

        registry.Register(new TestPlatformProvider("test-platform"));

        Assert.Equal(1, registry.Count);
    }

    [Fact]
    public void Register_ShouldRejectDuplicateId()
    {
        var registry = new PlatformRegistry();

        registry.Register(new TestPlatformProvider("test-platform"));

        Assert.Throws<InvalidOperationException>(
            () => registry.Register(
                new TestPlatformProvider("test-platform")));
    }

    [Fact]
    public void TryGet_ShouldIgnoreLetterCase()
    {
        var registry = new PlatformRegistry();
        var provider = new TestPlatformProvider("windows-host");

        registry.Register(provider);

        var found = registry.TryGet(
            "WINDOWS-HOST",
            out var result);

        Assert.True(found);
        Assert.Same(provider, result);
    }

    [Fact]
    public void Unregister_ShouldRemoveProvider()
    {
        var registry = new PlatformRegistry();

        registry.Register(new TestPlatformProvider("test-platform"));

        var removed = registry.Unregister("test-platform");

        Assert.True(removed);
        Assert.Equal(0, registry.Count);
    }

    [Fact]
    public void GetAll_ShouldReturnRegisteredProviders()
    {
        var registry = new PlatformRegistry();

        registry.Register(new TestPlatformProvider("platform-one"));
        registry.Register(new TestPlatformProvider("platform-two"));

        var providers = registry.GetAll();

        Assert.Equal(2, providers.Count);
    }
}