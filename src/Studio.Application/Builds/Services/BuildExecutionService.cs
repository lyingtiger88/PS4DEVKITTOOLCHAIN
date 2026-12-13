using System.Collections.Concurrent;
using Studio.Application.Builds.Contracts;
using Studio.Application.Builds.Models;

namespace Studio.Application.Builds.Services;

/// <summary>
/// Coordinates the configure/build phases and prevents concurrent writes to the same build directory.
/// </summary>
public sealed class BuildExecutionService : IBuildExecutionService
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> DirectoryLocks =
        new(OperatingSystem.IsWindows()
            ? StringComparer.OrdinalIgnoreCase
            : StringComparer.Ordinal);

    private readonly CMakeBuildPlanFactory _planFactory;
    private readonly ICMakeProcessRunner _processRunner;

    public BuildExecutionService(
        CMakeBuildPlanFactory planFactory,
        ICMakeProcessRunner processRunner)
    {
        ArgumentNullException.ThrowIfNull(planFactory);
        ArgumentNullException.ThrowIfNull(processRunner);

        _planFactory = planFactory;
        _processRunner = processRunner;
    }

    public async Task<BuildExecutionReport> ExecuteAsync(
        CMakeBuildConfiguration configuration,
        IProgress<BuildProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var buildId = Guid.NewGuid();
        var startedAt = DateTimeOffset.UtcNow;
        var logs = new ConcurrentQueue<BuildLogEntry>();
        var configureExitCode = (int?)null;
        var buildExitCode = (int?)null;
        var status = BuildExecutionStatus.Queued;
        string? message = "Build is waiting for its build directory.";

        ReportProgress(progress, new BuildProgress(buildId, status, Message: message));

        SemaphoreSlim? directoryLock = null;
        var lockAcquired = false;

        try
        {
            var plan = _planFactory.Create(configuration);
            var normalizedBuildDirectory = Path.GetFullPath(configuration.BuildDirectory);
            directoryLock = DirectoryLocks.GetOrAdd(
                normalizedBuildDirectory,
                static _ => new SemaphoreSlim(1, 1));

            await directoryLock.WaitAsync(cancellationToken);
            lockAcquired = true;

            cancellationToken.ThrowIfCancellationRequested();

            status = BuildExecutionStatus.Configuring;
            message = "Configuring CMake project.";
            ReportProgress(progress, new BuildProgress(
                buildId, status, BuildProcessPhase.Configure, Message: message));

            var configureResult = await _processRunner.RunAsync(
                plan.ConfigureCommand,
                BuildProcessPhase.Configure,
                entry =>
                {
                    logs.Enqueue(entry);
                    ReportProgress(progress, new BuildProgress(
                        buildId, status, BuildProcessPhase.Configure, entry));
                },
                cancellationToken);

            configureExitCode = configureResult.ExitCode;
            if (configureExitCode != 0)
            {
                status = BuildExecutionStatus.Failed;
                message = $"CMake configure failed with exit code {configureExitCode}.";
                return CreateReport();
            }

            cancellationToken.ThrowIfCancellationRequested();

            status = BuildExecutionStatus.Building;
            message = "Building configured project.";
            ReportProgress(progress, new BuildProgress(
                buildId, status, BuildProcessPhase.Build, Message: message));

            var buildResult = await _processRunner.RunAsync(
                plan.BuildCommand,
                BuildProcessPhase.Build,
                entry =>
                {
                    logs.Enqueue(entry);
                    ReportProgress(progress, new BuildProgress(
                        buildId, status, BuildProcessPhase.Build, entry));
                },
                cancellationToken);

            buildExitCode = buildResult.ExitCode;
            status = buildExitCode == 0
                ? BuildExecutionStatus.Succeeded
                : BuildExecutionStatus.Failed;
            message = status == BuildExecutionStatus.Succeeded
                ? "Build completed successfully."
                : $"CMake build failed with exit code {buildExitCode}.";

            return CreateReport();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            status = BuildExecutionStatus.Cancelled;
            message = "Build was cancelled.";
            return CreateReport();
        }
        catch (Exception exception)
        {
            status = BuildExecutionStatus.Failed;
            message = exception.Message;
            return CreateReport();
        }
        finally
        {
            if (lockAcquired)
                directoryLock!.Release();

            if (status is BuildExecutionStatus.Succeeded
                or BuildExecutionStatus.Failed
                or BuildExecutionStatus.Cancelled)
            {
                ReportProgress(progress, new BuildProgress(
                    buildId, status, Message: message));
            }
        }

        BuildExecutionReport CreateReport() =>
            new(
                buildId,
                configuration.SourceDirectory,
                configuration.BuildDirectory,
                configuration.Generator,
                configuration.BuildType,
                startedAt,
                DateTimeOffset.UtcNow,
                status,
                configureExitCode,
                buildExitCode,
                logs.ToArray(),
                message);
    }

    private static void ReportProgress(
        IProgress<BuildProgress>? progress,
        BuildProgress update) => progress?.Report(update);
}
