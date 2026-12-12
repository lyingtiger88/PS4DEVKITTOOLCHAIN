using CommunityToolkit.Mvvm.ComponentModel;
using Studio.Application.Platforms.Contracts;
using Studio.Application.Platforms.Services;
using Studio.Core.Platforms.Providers;
using Studio.Core.Platforms.Registry;
using System.Collections.ObjectModel;

namespace Studio.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } =
        "PS4 DevKit Studio";

    [ObservableProperty]
    public partial string StatusMessage { get; set; } =
        "Platform catalog initialized.";

    public ObservableCollection<PlatformItemViewModel> Platforms { get; } = [];

    public MainViewModel()
    {
        var registry = new PlatformRegistry();
        registry.Register(new WindowsHostProvider());

        IPlatformCatalog platformCatalog = new PlatformCatalog(registry);
        var platforms = platformCatalog.GetAll();

        foreach (var descriptor in platforms)
        {
            Platforms.Add(new PlatformItemViewModel(descriptor));
        }

        StatusMessage =
            $"{platforms.Count} platform provider registered.";
    }
}
