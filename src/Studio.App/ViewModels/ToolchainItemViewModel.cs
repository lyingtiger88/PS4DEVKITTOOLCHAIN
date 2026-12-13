using System.Text.RegularExpressions;
using Avalonia.Media;
using Studio.Application.Toolchains.Models;

namespace Studio.App.ViewModels;

public sealed class ToolchainItemViewModel
{
    private static readonly Regex VersionPattern = new(
        @"(?<![A-Za-z0-9])v?(\d+(?:\.[0-9A-Za-z]+)*)",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public string Name { get; }
    public string Status { get; }
    public IBrush StatusBrush { get; }
    public string Version { get; }
    public string ExecutablePath { get; }
    public string DiscoverySource { get; }
    public string Details { get; }

    public ToolchainItemViewModel(ToolchainInspectionItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        Name = item.Detection.DisplayName;
        ExecutablePath = item.Detection.ExecutablePath ?? "Not available";
        DiscoverySource = item.Detection.DiscoverySource;

        if (!item.Detection.IsFound)
        {
            Status = "Not found";
            StatusBrush = Brushes.Orange;
            Version = "Not available";
            Details = item.Detection.Message;
            return;
        }

        if (item.VersionProbe is null)
        {
            Status = "Found, version not queried";
            StatusBrush = Brushes.Gray;
            Version = "Not queried";
            Details = item.Detection.Message;
            return;
        }

        var probe = item.VersionProbe;
        Status = probe.Status switch
        {
            ToolVersionProbeStatus.Succeeded => "Available",
            ToolVersionProbeStatus.TimedOut => "Timed out",
            _ => "Version query failed"
        };

        StatusBrush = probe.Status switch
        {
            ToolVersionProbeStatus.Succeeded => Brushes.MediumSeaGreen,
            ToolVersionProbeStatus.TimedOut => Brushes.Orange,
            _ => Brushes.IndianRed
        };

        var output = string.Join(
            Environment.NewLine,
            new[] { probe.StandardOutput, probe.StandardError }
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => value.Trim()));

        if (probe.Status == ToolVersionProbeStatus.Succeeded)
        {
            var match = VersionPattern.Match(output);
            Version = match.Success
                ? match.Groups[1].Value
                : FirstNonEmptyLine(output) ?? "Version reported";
        }
        else
        {
            Version = "Version unavailable";
        }

        Details = string.Join(
            Environment.NewLine,
            new[] { probe.Message, output }
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Distinct());
    }

    private static string? FirstNonEmptyLine(string value) =>
        value.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .FirstOrDefault(line => line.Length > 0);
}
