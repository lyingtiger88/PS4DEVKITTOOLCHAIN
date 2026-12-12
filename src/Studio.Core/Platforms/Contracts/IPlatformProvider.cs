using Studio.Core.Platforms.Models;

namespace Studio.Core.Platforms.Contracts;

public interface IPlatformProvider
{
    PlatformDescriptor Descriptor { get; }
}
