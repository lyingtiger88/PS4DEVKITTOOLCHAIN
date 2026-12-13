using Studio.Application.Builds.Models;

namespace Studio.Application.Builds.Contracts;

public interface IBuildExecutionService
{
    Task<BuildExecutionReport> ExecuteAsync(
        CMakeBuildConfiguration configuration,
        IProgress<BuildProgress>? progress = null,
        CancellationToken cancellationToken = default
    );
}
