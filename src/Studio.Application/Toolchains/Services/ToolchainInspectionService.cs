using Studio.Application.Toolchains.Contracts;
using Studio.Application.Toolchains.Models;

namespace Studio.Application.Toolchains.Services;

/// <summary>
/// Coordinates tool discovery and bounded version probes.
/// Only executables returned by the detector are passed to the process probe.
/// </summary>
public sealed class ToolchainInspectionService : IToolchainInspectionService
{
    private readonly IToolCatalog _catalog;
    private readonly IToolchainDetector _detector;
    private readonly IToolVersionProbe _versionProbe;

    public ToolchainInspectionService(
        IToolCatalog catalog,
        IToolchainDetector detector,
        IToolVersionProbe versionProbe)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(detector);
        ArgumentNullException.ThrowIfNull(versionProbe);

        _catalog = catalog;
        _detector = detector;
        _versionProbe = versionProbe;
    }

    public async Task<IReadOnlyList<ToolchainInspectionItem>> InspectAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var definitions = _catalog.GetAll();
        var detections = await _detector.DetectAsync(definitions, cancellationToken);
        var definitionsById = definitions.ToDictionary(tool => tool.Id, StringComparer.OrdinalIgnoreCase);
        var results = new List<ToolchainInspectionItem>(detections.Count);

        foreach (var detection in detections)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!detection.IsFound || string.IsNullOrWhiteSpace(detection.ExecutablePath))
            {
                results.Add(new ToolchainInspectionItem(detection, null));
                continue;
            }

            if (!definitionsById.TryGetValue(detection.ToolId, out var definition))
            {
                results.Add(new ToolchainInspectionItem(detection, null));
                continue;
            }

            var arguments = definition.VersionArguments ?? ["--version"];
            var timeout = definition.VersionTimeout ?? TimeSpan.FromSeconds(5);

            var probeResult = await _versionProbe.ProbeAsync(
                new ToolVersionProbeDefinition(
                    detection.ExecutablePath,
                    arguments,
                    timeout),
                cancellationToken);

            results.Add(new ToolchainInspectionItem(detection, probeResult));
        }

        return results;
    }
}
