using Studio.Application.Builds.Contracts;
using Studio.Application.Builds.Models;
using Studio.Application.Builds.Services;

namespace Studio.Core.Tests;

public sealed class BuildExecutionServiceTests
{
    [Fact]
    public async Task ExecuteAsync_WhenBothPhasesSucceed_ReturnsSucceededReport()
    {
        var runner = new FakeCMakeProcessRunner((command, phase, output, _) =>
        {
            output?.Invoke(new BuildLogEntry(
                DateTimeOffset.UtcNow,
                phase,
                BuildOutputStream.StandardOutput,
                $"{phase} output"));
            return Task.FromResult(new BuildProcessResult(0));
        });
        var service = CreateService(runner);
        var progress = new RecordingProgress<BuildProgress>();

        var report = await service.ExecuteAsync(CreateConfiguration(), progress);

        Assert.Equal(BuildExecutionStatus.Succeeded, report.Status);
        Assert.Equal(0, report.ConfigureExitCode);
        Assert.Equal(0, report.BuildExitCode);
        Assert.Equal(2, runner.Invocations.Count);
        Assert.Equal(new[] { BuildProcessPhase.Configure, BuildProcessPhase.Build },
            runner.Invocations.Select(invocation => invocation.Phase));
        Assert.Equal(2, report.Logs.Count);
        Assert.Contains(progress.Items, item => item.Status == BuildExecutionStatus.Configuring);
        Assert.Contains(progress.Items, item => item.Status == BuildExecutionStatus.Building);
        Assert.Contains(progress.Items, item => item.Status == BuildExecutionStatus.Succeeded);
    }

    [Fact]
    public async Task ExecuteAsync_WhenConfigureFails_DoesNotRunBuildPhase()
    {
        var runner = new FakeCMakeProcessRunner((_, _, _, _) =>
            Task.FromResult(new BuildProcessResult(17)));
        var service = CreateService(runner);
        var progress = new RecordingProgress<BuildProgress>();

        var report = await service.ExecuteAsync(CreateConfiguration(), progress);

        Assert.Equal(BuildExecutionStatus.Failed, report.Status);
        Assert.Equal(17, report.ConfigureExitCode);
        Assert.Null(report.BuildExitCode);
        Assert.Single(runner.Invocations);
        Assert.Contains(progress.Items, item => item.Status == BuildExecutionStatus.Failed);
        Assert.Contains("configure failed", report.Message!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ExecuteAsync_WhenCancelledWhileWaitingForDirectoryLock_ReturnsCancelled()
    {
        var buildDirectory = Path.Combine(
            Path.GetTempPath(),
            "StudioBuildExecutionTests",
            Guid.NewGuid().ToString("N"));
        var enteredRunner = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseRunner = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        var runner = new FakeCMakeProcessRunner(async (_, _, _, cancellationToken) =>
        {
            enteredRunner.TrySetResult(true);
            await releaseRunner.Task.WaitAsync(cancellationToken);
            return new BuildProcessResult(0);
        });

        var service = CreateService(runner);
        var configuration = CreateConfiguration(buildDirectory);
        var firstBuild = service.ExecuteAsync(configuration);
        await enteredRunner.Task.WaitAsync(TimeSpan.FromSeconds(5));

        using var cancellation = new CancellationTokenSource();
        var secondProgress = new RecordingProgress<BuildProgress>();
        var secondBuild = service.ExecuteAsync(
            configuration, secondProgress, cancellation.Token);
        cancellation.Cancel();

        var secondReport = await secondBuild;
        releaseRunner.TrySetResult(true);
        var firstReport = await firstBuild;

        Assert.Equal(BuildExecutionStatus.Cancelled, secondReport.Status);
        Assert.Contains(secondProgress.Items,
            item => item.Status == BuildExecutionStatus.Cancelled);
        Assert.Equal(BuildExecutionStatus.Succeeded, firstReport.Status);
        Assert.Equal(2, runner.Invocations.Count);
    }

    private static BuildExecutionService CreateService(FakeCMakeProcessRunner runner) =>
        new(new CMakeBuildPlanFactory(), runner);

    private static CMakeBuildConfiguration CreateConfiguration(string? buildDirectory = null)
    {
        var root = Path.Combine(Path.GetTempPath(), "StudioBuildExecutionTests");
        return new CMakeBuildConfiguration(
            root,
            buildDirectory ?? Path.Combine(root, Guid.NewGuid().ToString("N")),
            Path.Combine(root, "cmake"),
            CMakeBuildGenerator.Ninja,
            CMakeBuildType.Debug,
            NinjaExecutablePath: Path.Combine(root, "ninja"));
    }

    private sealed class RecordingProgress<T> : IProgress<T>
    {
        public List<T> Items { get; } = [];

        public void Report(T value) => Items.Add(value);
    }

    private sealed class FakeCMakeProcessRunner : ICMakeProcessRunner
    {
        private readonly Func<
            CMakeProcessCommand,
            BuildProcessPhase,
            Action<BuildLogEntry>?,
            CancellationToken,
            Task<BuildProcessResult>> _run;

        public FakeCMakeProcessRunner(
            Func<
                CMakeProcessCommand,
                BuildProcessPhase,
                Action<BuildLogEntry>?,
                CancellationToken,
                Task<BuildProcessResult>> run)
        {
            _run = run;
        }

        public List<(CMakeProcessCommand Command, BuildProcessPhase Phase)> Invocations { get; } = [];

        public Task<BuildProcessResult> RunAsync(
            CMakeProcessCommand command,
            BuildProcessPhase phase,
            Action<BuildLogEntry>? onOutput = null,
            CancellationToken cancellationToken = default)
        {
            Invocations.Add((command, phase));
            return _run(command, phase, onOutput, cancellationToken);
        }
    }
}
