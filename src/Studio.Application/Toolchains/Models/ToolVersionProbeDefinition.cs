namespace Studio.Application.Toolchains.Models;

/// <summary>
/// Describes a bounded version-query process for a previously discovered executable.
/// The executable must be an explicit absolute path; it is never resolved through PATH here.
/// </summary>
public sealed record ToolVersionProbeDefinition(
    string ExecutablePath,
    IReadOnlyList<string> Arguments,
    TimeSpan Timeout
);
