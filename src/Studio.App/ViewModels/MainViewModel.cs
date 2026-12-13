using CommunityToolkit.Mvvm.ComponentModel;
using Studio.Application.Platforms.Contracts;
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

    public MainViewModel(IPlatformCatalog platformCatalog)
    {
        ArgumentNullException.ThrowIfNull(platformCatalog);

        var platforms = platformCatalog.GetAll();

        foreach (var descriptor in platforms)
        {
            Platforms.Add(new PlatformItemViewModel(descriptor));
        }

        StatusMessage = $"{platforms.Count} platform provider registered.";
    }
}
