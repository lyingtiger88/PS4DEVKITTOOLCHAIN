using Studio.Application.Builds.Models;

namespace Studio.Application.Builds.Services;

/// <summary>
/// Creates safe, shell-independent CMake configure and build process arguments.
/// </summary>
public sealed class CMakeBuildPlanFactory
{
    public CMakeBuildPlan Create(CMakeBuildConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        ValidateAbsolutePath(configuration.SourceDirectory, nameof(configuration.SourceDirectory));
        ValidateAbsolutePath(configuration.BuildDirectory, nameof(configuration.BuildDirectory));
        ValidateAbsolutePath(configuration.CMakeExecutablePath, nameof(configuration.CMakeExecutablePath));

        var configureArguments = new List<string>
        {
            "-S", configuration.SourceDirectory,
            "-B", configuration.BuildDirectory,
            "-G", GetGeneratorName(configuration.Generator)
        };

        if (configuration.Generator == CMakeBuildGenerator.Ninja)
        {
            if (string.IsNullOrWhiteSpace(configuration.NinjaExecutablePath))
                throw new ArgumentException("Ninja executable path is required when the Ninja generator is selected.", nameof(configuration));

            ValidateAbsolutePath(configuration.NinjaExecutablePath, nameof(configuration.NinjaExecutablePath));
            configureArguments.Add($"-DCMAKE_MAKE_PROGRAM={configuration.NinjaExecutablePath}");
            configureArguments.Add($"-DCMAKE_BUILD_TYPE={GetBuildTypeName(configuration.BuildType)}");
        }

        if (!string.IsNullOrWhiteSpace(configuration.CxxCompilerPath))
        {
            ValidateAbsolutePath(configuration.CxxCompilerPath, nameof(configuration.CxxCompilerPath));
            configureArguments.Add($"-DCMAKE_CXX_COMPILER={configuration.CxxCompilerPath}");
        }

        var buildArguments = new List<string>
        {
            "--build", configuration.BuildDirectory,
            "--config", GetBuildTypeName(configuration.BuildType)
        };

        return new CMakeBuildPlan(
            new CMakeProcessCommand(
                configuration.CMakeExecutablePath,
                configureArguments,
                configuration.SourceDirectory),
            new CMakeProcessCommand(
                configuration.CMakeExecutablePath,
                buildArguments,
                configuration.SourceDirectory));
    }

    private static string GetGeneratorName(CMakeBuildGenerator generator) =>
        generator switch
        {
            CMakeBuildGenerator.Ninja => "Ninja",
            CMakeBuildGenerator.VisualStudio2022 => "Visual Studio 17 2022",
            _ => throw new ArgumentOutOfRangeException(nameof(generator), generator, "Unsupported CMake generator.")
        };

    private static string GetBuildTypeName(CMakeBuildType buildType) =>
        buildType switch
        {
            CMakeBuildType.Debug => "Debug",
            CMakeBuildType.Release => "Release",
            CMakeBuildType.RelWithDebInfo => "RelWithDebInfo",
            CMakeBuildType.MinSizeRel => "MinSizeRel",
            _ => throw new ArgumentOutOfRangeException(nameof(buildType), buildType, "Unsupported CMake build type.")
        };

    private static void ValidateAbsolutePath(string path, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path))
            throw new ArgumentException("A non-empty absolute path is required.", parameterName);
    }
}
