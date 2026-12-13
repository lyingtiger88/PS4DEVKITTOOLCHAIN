namespace Studio.Application.Builds.Models;

public sealed record BuildExecutionReport(
    Guid BuildId,
    string SourceDirectory,
    string BuildDirectory,
    CMakeBuildGenerator Generator,
    CMakeBuildType BuildType,
    DateTimeOffset StartedAt,
    DateTimeOffset CompletedAt,
    BuildExecutionStatus Status,
    int? ConfigureExitCode,
    int? BuildExitCode,
    IReadOnlyList<BuildLogEntry> Logs,
    string? Message
);
