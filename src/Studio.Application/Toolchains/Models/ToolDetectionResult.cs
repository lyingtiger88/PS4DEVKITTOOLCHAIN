namespace Studio.Application.Toolchains.Models;

public sealed record ToolDetectionResult(
    string ToolId,
    string DisplayName,
    bool IsFound,
    string? ExecutablePath,
    string Message,
    string DiscoverySource = "Unknown"
);
