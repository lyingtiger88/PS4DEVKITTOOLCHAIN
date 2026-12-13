using Studio.Application.Builds.Models;
using Studio.Application.Builds.Services;

namespace Studio.Core.Tests;

public sealed class CMakeBuildPlanFactoryTests
{
    private readonly CMakeBuildPlanFactory _factory = new();

    [Fact]
    public void Create_NinjaConfiguration_ProducesConfigureAndBuildArguments()
    {
        var root = Path.Combine(Path.GetTempPath(), "StudioBuildPlanTests");
        var source = Path.Combine(root, "Source");
        var build = Path.Combine(root, "Build");
        var cmake = Path.Combine(root, "Tools", "cmake");
        var ninja = Path.Combine(root, "Tools", "ninja");
        var compiler = Path.Combine(root, "Tools", "clang++");

        var configuration = new CMakeBuildConfiguration(
            source,
            build,
            cmake,
            CMakeBuildGenerator.Ninja,
            CMakeBuildType.Debug,
            compiler,
            ninja);

        var plan = _factory.Create(configuration);

        Assert.Equal(cmake, plan.ConfigureCommand.ExecutablePath);
        Assert.Equal(source, plan.ConfigureCommand.WorkingDirectory);
        Assert.Contains("-G", plan.ConfigureCommand.Arguments);
        Assert.Contains("Ninja", plan.ConfigureCommand.Arguments);
        Assert.Contains($"-DCMAKE_MAKE_PROGRAM={ninja}", plan.ConfigureCommand.Arguments);
        Assert.Contains($"-DCMAKE_CXX_COMPILER={compiler}", plan.ConfigureCommand.Arguments);
        Assert.Contains("-DCMAKE_BUILD_TYPE=Debug", plan.ConfigureCommand.Arguments);

        Assert.Equal(
            new[] { "--build", build, "--config", "Debug" },
            plan.BuildCommand.Arguments);
    }

    [Fact]
    public void Create_VisualStudioConfiguration_UsesMultiConfigurationBuildType()
    {
        var root = Path.Combine(Path.GetTempPath(), "StudioBuildPlanTests");
        var source = Path.Combine(root, "Source");
        var build = Path.Combine(root, "Build");
        var cmake = Path.Combine(root, "Tools", "cmake");

        var configuration = new CMakeBuildConfiguration(
            source,
            build,
            cmake,
            CMakeBuildGenerator.VisualStudio2022,
            CMakeBuildType.Release);

        var plan = _factory.Create(configuration);

        Assert.Contains("Visual Studio 17 2022", plan.ConfigureCommand.Arguments);
        Assert.DoesNotContain(
            plan.ConfigureCommand.Arguments,
            argument => argument.StartsWith("-DCMAKE_BUILD_TYPE=", StringComparison.Ordinal));
        Assert.Equal("Release", plan.BuildCommand.Arguments[^1]);
    }

    [Fact]
    public void Create_NinjaWithoutExecutablePath_Throws()
    {
        var root = Path.Combine(Path.GetTempPath(), "StudioBuildPlanTests");

        var configuration = new CMakeBuildConfiguration(
            Path.Combine(root, "Source"),
            Path.Combine(root, "Build"),
            Path.Combine(root, "Tools", "cmake"),
            CMakeBuildGenerator.Ninja,
            CMakeBuildType.Debug);

        var exception = Assert.Throws<ArgumentException>(() => _factory.Create(configuration));

        Assert.Contains("Ninja executable path is required", exception.Message);
    }

    [Fact]
    public void Create_RelativeSourceDirectory_Throws()
    {
        var root = Path.Combine(Path.GetTempPath(), "StudioBuildPlanTests");

        var configuration = new CMakeBuildConfiguration(
            ".",
            Path.Combine(root, "Build"),
            Path.Combine(root, "Tools", "cmake"),
            CMakeBuildGenerator.Ninja,
            CMakeBuildType.Debug,
            NinjaExecutablePath: Path.Combine(root, "Tools", "ninja"));

        Assert.Throws<ArgumentException>(() => _factory.Create(configuration));
    }
}
