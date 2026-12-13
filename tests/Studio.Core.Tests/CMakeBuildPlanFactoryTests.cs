using Studio.Application.Builds.Models;
using Studio.Application.Builds.Services;

namespace Studio.Core.Tests;

public sealed class CMakeBuildPlanFactoryTests
{
    private readonly CMakeBuildPlanFactory _factory = new();

    [Fact]
    public void Create_NinjaConfiguration_ProducesConfigureAndBuildArguments()
    {
        var configuration = new CMakeBuildConfiguration(
            @"D:\Projects\Sample",
            @"D:\Builds\Sample",
            @"C:\Program Files\CMake\bin\cmake.exe",
            CMakeBuildGenerator.Ninja,
            CMakeBuildType.Debug,
            @"C:\Program Files\LLVM\bin\clang++.exe",
            @"D:\DevTools\Ninja\ninja.exe");

        var plan = _factory.Create(configuration);

        Assert.Equal(configuration.CMakeExecutablePath, plan.ConfigureCommand.ExecutablePath);
        Assert.Equal(configuration.SourceDirectory, plan.ConfigureCommand.WorkingDirectory);
        Assert.Contains("-G", plan.ConfigureCommand.Arguments);
        Assert.Contains("Ninja", plan.ConfigureCommand.Arguments);
        Assert.Contains(@"-DCMAKE_MAKE_PROGRAM=D:\DevTools\Ninja\ninja.exe", plan.ConfigureCommand.Arguments);
        Assert.Contains(@"-DCMAKE_CXX_COMPILER=C:\Program Files\LLVM\bin\clang++.exe", plan.ConfigureCommand.Arguments);
        Assert.Contains("-DCMAKE_BUILD_TYPE=Debug", plan.ConfigureCommand.Arguments);

        Assert.Equal(
            new[] { "--build", configuration.BuildDirectory, "--config", "Debug" },
            plan.BuildCommand.Arguments);
    }

    [Fact]
    public void Create_VisualStudioConfiguration_UsesMultiConfigurationBuildType()
    {
        var configuration = new CMakeBuildConfiguration(
            @"D:\Projects\Sample",
            @"D:\Builds\Sample",
            @"C:\Program Files\CMake\bin\cmake.exe",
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
        var configuration = new CMakeBuildConfiguration(
            @"D:\Projects\Sample",
            @"D:\Builds\Sample",
            @"C:\Program Files\CMake\bin\cmake.exe",
            CMakeBuildGenerator.Ninja,
            CMakeBuildType.Debug);

        var exception = Assert.Throws<ArgumentException>(() => _factory.Create(configuration));

        Assert.Contains("Ninja executable path is required", exception.Message);
    }

    [Fact]
    public void Create_RelativeSourceDirectory_Throws()
    {
        var configuration = new CMakeBuildConfiguration(
            ".",
            @"D:\Builds\Sample",
            @"C:\Program Files\CMake\bin\cmake.exe",
            CMakeBuildGenerator.Ninja,
            CMakeBuildType.Debug,
            NinjaExecutablePath: @"D:\DevTools\Ninja\ninja.exe");

        Assert.Throws<ArgumentException>(() => _factory.Create(configuration));
    }
}
