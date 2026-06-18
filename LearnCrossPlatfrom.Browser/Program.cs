using Avalonia;
using Avalonia.Browser;
using LearnCrossPlatfrom;
using LearnCrossPlatfrom.Browser.Services;
using LearnCrossPlatfrom.Services;
using ReactiveUI.Avalonia;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

internal sealed partial class Program
{
    private static Task Main(string[] args)
    {
        App.Services.AddSingleton<IStorageService, BrowserStorageService>();
        return BuildAvaloniaApp()
            .WithInterFont()
#if DEBUG
            .WithDeveloperTools()
#endif
            .UseReactiveUI()
            .StartBrowserAppAsync("out");
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>();
}