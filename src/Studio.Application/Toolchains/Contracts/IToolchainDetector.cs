using Studio.Application.Toolchains.Models;

namespace Studio.Application.Toolchains.Contracts;

public interface IToolchainDetector
{
    Task<IReadOnlyList<ToolDetectionResult>> DetectAsync(
        IReadOnlyCollection<ToolDefinition> tools,
        CancellationToken cancellationToken = default
    );
}
