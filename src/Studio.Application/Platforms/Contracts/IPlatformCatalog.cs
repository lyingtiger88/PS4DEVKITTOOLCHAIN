using Studio.Core.Platforms.Models;

namespace Studio.Application.Platforms.Contracts;

public interface IPlatformCatalog
{
    IReadOnlyList<PlatformDescriptor> GetAll();
}
