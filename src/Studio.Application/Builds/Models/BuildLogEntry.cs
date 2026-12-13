namespace Studio.Application.Builds.Models;

public sealed record BuildLogEntry(
    DateTimeOffset Timestamp,
    BuildProcessPhase Phase,
    BuildOutputStream Stream,
    string Message
);
