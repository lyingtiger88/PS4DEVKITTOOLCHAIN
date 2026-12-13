using Studio.Application.Toolchains.Models;

namespace Studio.Application.Toolchains.Contracts;

public interface IToolchainInspectionService
{
    Task<IReadOnlyList<ToolchainInspectionItem>> InspectAsync(
        CancellationToken cancellationToken = default
    );
}
