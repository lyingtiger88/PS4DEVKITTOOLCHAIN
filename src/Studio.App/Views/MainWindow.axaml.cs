using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Studio.App.ViewModels;

namespace Studio.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void BrowseCustomSearchPath_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel viewModel)
            return;

        var folders = await StorageProvider.OpenFolderPickerAsync(
            new FolderPickerOpenOptions
            {
                Title = "Select a custom toolchain search folder",
                AllowMultiple = false
            });

        var selectedFolder = folders.FirstOrDefault();
        if (selectedFolder?.Path is null)
            return;

        viewModel.CustomSearchPathInput = selectedFolder.Path.LocalPath;
        await viewModel.AddCustomSearchPathCommand.ExecuteAsync(null);
    }
}
