using Studio.Application.Toolchains.Models;

namespace Studio.App.ViewModels;

public sealed class ToolchainItemViewModel
{
    public string Name { get; }
    public string Status { get; }
    public string Version { get; }
    public string ExecutablePath { get; }
    public string Details { get; }

    public ToolchainItemViewModel(ToolchainInspectionItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        Name = item.Detection.DisplayName;
        ExecutablePath = item.Detection.ExecutablePath ?? "Not available";

        if (!item.Detection.IsFound)
        {
            Status = "Not found";
            Version = "Not available";
            Details = item.Detection.Message;
            return;
        }

        if (item.VersionProbe is null)
        {
            Status = "Found";
            Version = "Not queried";
            Details = item.Detection.Message;
            return;
        }

        Status = item.VersionProbe.Status switch
        {
            ToolVersionProbeStatus.Succeeded => "Available",
            ToolVersionProbeStatus.TimedOut => "Timed out",
            _ => "Version query failed"
        };

        var output = string.Join(
            Environment.NewLine,
            new[] { item.VersionProbe.StandardOutput, item.VersionProbe.StandardError }
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => value.Trim()));

        Version = string.IsNullOrWhiteSpace(output)
            ? item.VersionProbe.Message
            : output;

        Details = item.VersionProbe.Message;
    }
}
