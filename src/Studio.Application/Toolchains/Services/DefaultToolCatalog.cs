using Studio.Application.Toolchains.Contracts;
using Studio.Application.Toolchains.Models;

namespace Studio.Application.Toolchains.Services;

/// <summary>
/// Provides the initial cross-platform development tool definitions.
/// Executable names are resolved by the detector; version arguments are passed
/// directly to the discovered executable without invoking a shell.
/// </summary>
public sealed class DefaultToolCatalog : IToolCatalog
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(5);

    private static readonly IReadOnlyList<ToolDefinition> Tools =
    [
        new("git", "Git", ["git"], ["--version"], DefaultTimeout),
        new("dotnet", ".NET SDK", ["dotnet"], ["--version"], DefaultTimeout),
        new("cmake", "CMake", ["cmake"], ["--version"], DefaultTimeout),
        new("ninja", "Ninja", ["ninja"], ["--version"], DefaultTimeout),
        new("clang", "Clang", ["clang"], ["--version"], DefaultTimeout)
    ];

    public IReadOnlyList<ToolDefinition> GetAll() => Tools;
}
