namespace Studio.Application.Toolchains.Models;

/// <summary>
/// Describes how to locate a development tool and query its version.
/// </summary>
public sealed record ToolDefinition(
    string Id,
    string DisplayName,
    IReadOnlyList<string> ExecutableNames,
    IReadOnlyList<string>? VersionArguments = null,
    TimeSpan? VersionTimeout = null
);
