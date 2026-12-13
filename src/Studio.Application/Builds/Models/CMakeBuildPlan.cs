namespace Studio.Application.Builds.Models;

/// <summary>
/// The configure and build invocations generated from one build configuration.
/// </summary>
public sealed record CMakeBuildPlan(
    CMakeProcessCommand ConfigureCommand,
    CMakeProcessCommand BuildCommand
);
