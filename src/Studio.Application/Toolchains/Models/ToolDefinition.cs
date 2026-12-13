namespace Studio.Application.Toolchains.Models;

public sealed record ToolDefinition(
    string Id,
    string DisplayName,
    IReadOnlyList<string> ExecutableNames
);
