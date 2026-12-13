namespace Studio.Application.Builds.Models;

/// <summary>
/// A process invocation represented without shell command-line concatenation.
/// </summary>
public sealed record CMakeProcessCommand(
    string ExecutablePath,
    IReadOnlyList<string> Arguments,
    string WorkingDirectory
);
