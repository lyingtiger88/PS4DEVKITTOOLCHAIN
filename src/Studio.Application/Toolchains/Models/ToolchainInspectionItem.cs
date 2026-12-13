namespace Studio.Application.Toolchains.Models;

/// <summary>
/// Combines executable discovery and the optional version-probe result for one tool.
/// </summary>
public sealed record ToolchainInspectionItem(
    ToolDetectionResult Detection,
    ToolVersionProbeResult? VersionProbe
);
