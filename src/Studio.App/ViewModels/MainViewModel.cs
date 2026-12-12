
using CommunityToolkit.Mvvm.ComponentModel;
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
        "Platform registry initialized.";

    public ObservableCollection<PlatformItemViewModel> Platforms { get; } = [];

    public MainViewModel()
    {
        var registry = new PlatformRegistry();

        registry.Register(new WindowsHostProvider());

        foreach (var provider in registry.GetAll())
        {
            Platforms.Add(
                new PlatformItemViewModel(provider.Descriptor));
        }

        StatusMessage =
            $"{registry.Count} platform provider registered.";
    }
}
