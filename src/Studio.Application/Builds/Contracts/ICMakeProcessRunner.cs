using Studio.Application.Builds.Models;

namespace Studio.Application.Builds.Contracts;

/// <summary>
/// Runs one process invocation and streams each output line to the caller.
/// Implementations must not invoke a command shell.
/// </summary>
public interface ICMakeProcessRunner
{
    Task<BuildProcessResult> RunAsync(
        CMakeProcessCommand command,
        BuildProcessPhase phase,
        Action<BuildLogEntry>? onOutput = null,
        CancellationToken cancellationToken = default
    );
}
