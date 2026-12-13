namespace Studio.Application.Builds.Models;

public sealed record BuildProgress(
    Guid BuildId,
    BuildExecutionStatus Status,
    BuildProcessPhase? Phase = null,
    BuildLogEntry? LogEntry = null,
    string? Message = null
);
