using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Studio.App.ViewModels;
using Studio.App.Views;
using Studio.Application.Builds.Contracts;
using Studio.Application.Builds.Services;
using Studio.Application.Platforms.Contracts;
using Studio.Application.Platforms.Services;
using Studio.Application.Toolchains.Contracts;
using Studio.Application.Toolchains.Services;
using Studio.Core.Platforms.Models;
using Studio.Core.Platforms.Providers;
using Studio.Core.Platforms.Registry;
using Studio.Infrastructure.Builds;
using Studio.Infrastructure.Toolchains;

namespace Studio.App;

public partial class App : Avalonia.Application
{
    private ServiceProvider? _serviceProvider;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var services = new ServiceCollection();

            services.AddSingleton<PlatformRegistry>(_ =>
            {
                var registry = new PlatformRegistry();
                registry.Register(new WindowsHostProvider());
                return registry;
            });
            services.AddSingleton<IPlatformCatalog, PlatformCatalog>();

            services.AddSingleton<IToolCatalog, DefaultToolCatalog>();
            services.AddSingleton<IToolchainSearchPathStore, JsonToolchainSearchPathStore>();
            services.AddSingleton<IToolchainDetector>(provider =>
                new PathToolchainDetector(
                    provider.GetRequiredService<IToolchainSearchPathStore>()));
            services.AddSingleton<IToolVersionProbe, ProcessToolVersionProbe>();
            services.AddSingleton<IToolchainInspectionService, ToolchainInspectionService>();

            services.AddSingleton<CMakeBuildPlanFactory>();
            services.AddSingleton<ICMakeProcessRunner, ProcessCMakeRunner>();
            services.AddSingleton<IBuildExecutionService, BuildExecutionService>();

            services.AddTransient<MainViewModel>();

            _serviceProvider = services.BuildServiceProvider();

            desktop.MainWindow = new MainWindow
            {
                DataContext = _serviceProvider.GetRequiredService<MainViewModel>(),
            };

            desktop.Exit += (_, _) => _serviceProvider.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
