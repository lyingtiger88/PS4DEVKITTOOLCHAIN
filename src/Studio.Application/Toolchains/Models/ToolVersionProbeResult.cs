namespace Studio.Application.Toolchains.Models;

public sealed record ToolVersionProbeResult(
    ToolVersionProbeStatus Status,
    int? ExitCode,
    string StandardOutput,
    string StandardError,
    TimeSpan Duration,
    string Message
);
