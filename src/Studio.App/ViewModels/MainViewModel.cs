using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Studio.Application.Platforms.Contracts;
using Studio.Application.Toolchains.Contracts;
using Studio.Application.Toolchains.Models;
using System.Collections.ObjectModel;

namespace Studio.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IToolchainInspectionService _toolchainInspectionService;

    [ObservableProperty]
    public partial string Greeting { get; set; } =
        "PS4 DevKit Studio";

    [ObservableProperty]
    public partial string StatusMessage { get; set; } =
        "Platform catalog initialized.";

    [ObservableProperty]
    private string toolchainStatusMessage = "Toolchains have not been inspected.";

    [ObservableProperty]
    private bool isInspectingToolchains;

    public ObservableCollection<PlatformItemViewModel> Platforms { get; } = [];

    public ObservableCollection<ToolchainItemViewModel> Toolchains { get; } = [];

    public MainViewModel(
        IPlatformCatalog platformCatalog,
        IToolchainInspectionService toolchainInspectionService)
    {
        ArgumentNullException.ThrowIfNull(platformCatalog);
        ArgumentNullException.ThrowIfNull(toolchainInspectionService);

        _toolchainInspectionService = toolchainInspectionService;

        var platforms = platformCatalog.GetAll();

        foreach (var descriptor in platforms)
        {
            Platforms.Add(new PlatformItemViewModel(descriptor));
        }

        StatusMessage = $"{platforms.Count} platform provider registered.";
    }

    [RelayCommand]
    private async Task InspectToolchainsAsync()
    {
        if (IsInspectingToolchains)
            return;

        try
        {
            IsInspectingToolchains = true;
            ToolchainStatusMessage = "Inspecting installed development tools...";
            Toolchains.Clear();

            var results = await _toolchainInspectionService.InspectAsync();

            foreach (var result in results)
            {
                Toolchains.Add(new ToolchainItemViewModel(result));
            }

            var foundCount = results.Count(result => result.Detection.IsFound);
            ToolchainStatusMessage =
                $"Inspection complete. Found {foundCount} of {results.Count} tools.";
        }
        catch (Exception exception)
        {
            ToolchainStatusMessage = $"Toolchain inspection failed: {exception.Message}";
        }
        finally
        {
            IsInspectingToolchains = false;
        }
    }
}
