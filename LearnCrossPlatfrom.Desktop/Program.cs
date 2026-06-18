using Avalonia;
using LearnCrossPlatfrom.Desktop.Services;
using LearnCrossPlatfrom.Services;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI.Avalonia;
using System;

namespace LearnCrossPlatfrom.Desktop
{
    internal sealed class Program
    {
        // Initialization code. Don't use any Avalonia, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        [STAThread]
        public static void Main(string[] args)
        {
            App.Services.AddSingleton<IStorageService, FileStorageService>();
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        // Avalonia configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
#if DEBUG
                .WithDeveloperTools()
#endif
                .WithInterFont()
                .UseReactiveUI()
                .LogToTrace();
    }
}
