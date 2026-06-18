using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LearnCrossPlatfrom.Services;
using LearnCrossPlatfrom.ViewModels;
using LearnCrossPlatfrom.Views;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace LearnCrossPlatfrom
{
    public partial class App : Application
    {
        public static IServiceCollection Services { get; } = new ServiceCollection();
        private IServiceProvider _provider = null!;
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            _provider = Services.BuildServiceProvider();
            var vm = new MainViewModel(_provider.GetRequiredService<IStorageService>());

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow { DataContext = vm };
            }
            else if (ApplicationLifetime is IActivityApplicationLifetime activity)
            {
                activity.MainViewFactory = () => new MainView { DataContext = vm };
            }
            else if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
            {
                singleView.MainView = new MainView { DataContext = vm };
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}