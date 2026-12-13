using Studio.Application.Toolchains.Models;

namespace Studio.Application.Toolchains.Contracts;

public interface IToolVersionProbe
{
    Task<ToolVersionProbeResult> ProbeAsync(
        ToolVersionProbeDefinition definition,
        CancellationToken cancellationToken = default
    );
}
