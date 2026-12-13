namespace Studio.Application.Builds.Models;

/// <summary>
/// User-selected settings for a local CMake build.
/// Executable paths must point to tools already discovered or selected by the user.
/// </summary>
public sealed record CMakeBuildConfiguration(
    string SourceDirectory,
    string BuildDirectory,
    string CMakeExecutablePath,
    CMakeBuildGenerator Generator,
    CMakeBuildType BuildType,
    string? CxxCompilerPath = null,
    string? NinjaExecutablePath = null
);
