using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Studio.Application.Platforms.Contracts;
using Studio.Application.Toolchains.Contracts;
using Studio.Application.Toolchains.Models;
using System.Collections.ObjectModel;
using System.Reflection;

namespace Studio.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IToolchainInspectionService _toolchainInspectionService;
    private readonly IToolchainSearchPathStore _searchPathStore;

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

    [ObservableProperty]
    private string customSearchPathInput = string.Empty;

    [ObservableProperty]
    private string searchPathStatusMessage = "Custom search paths are stored for the current Windows user.";

    public string AppVersion { get; } =
        typeof(MainViewModel).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion ?? "0.0.0-unknown";

    public string AppVersionLabel => $"Version {AppVersion}";

    public ObservableCollection<string> CustomSearchPaths { get; } = [];

    public ObservableCollection<PlatformItemViewModel> Platforms { get; } = [];

    public ObservableCollection<ToolchainItemViewModel> Toolchains { get; } = [];

    public MainViewModel(
        IPlatformCatalog platformCatalog,
        IToolchainInspectionService toolchainInspectionService,
        IToolchainSearchPathStore searchPathStore)
    {
        ArgumentNullException.ThrowIfNull(platformCatalog);
        ArgumentNullException.ThrowIfNull(toolchainInspectionService);
        ArgumentNullException.ThrowIfNull(searchPathStore);

        _toolchainInspectionService = toolchainInspectionService;
        _searchPathStore = searchPathStore;

        var platforms = platformCatalog.GetAll();

        foreach (var descriptor in platforms)
        {
            Platforms.Add(new PlatformItemViewModel(descriptor));
        }

        StatusMessage = $"{platforms.Count} platform provider registered.";
    }


    [RelayCommand]
    private async Task AddCustomSearchPathAsync()
    {
        try
        {
            await _searchPathStore.AddPathAsync(CustomSearchPathInput);
            await LoadCustomSearchPathsAsync();
            SearchPathStatusMessage = "Custom search path saved.";
        }
        catch (Exception exception)
        {
            SearchPathStatusMessage = exception.Message;
        }
    }

    [RelayCommand]
    private async Task RemoveCustomSearchPathAsync()
    {
        try
        {
            await _searchPathStore.RemovePathAsync(CustomSearchPathInput);
            await LoadCustomSearchPathsAsync();
            SearchPathStatusMessage = "Custom search path removed if it was registered.";
        }
        catch (Exception exception)
        {
            SearchPathStatusMessage = exception.Message;
        }
    }

    private async Task LoadCustomSearchPathsAsync()
    {
        var paths = await _searchPathStore.GetPathsAsync();
        CustomSearchPaths.Clear();

        foreach (var path in paths)
            CustomSearchPaths.Add(path);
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
            await LoadCustomSearchPathsAsync();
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
