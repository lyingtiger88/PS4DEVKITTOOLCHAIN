using Studio.Application.Toolchains.Models;

namespace Studio.Application.Toolchains.Contracts;

public interface IToolCatalog
{
    IReadOnlyList<ToolDefinition> GetAll();
}
