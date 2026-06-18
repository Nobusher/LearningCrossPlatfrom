using Android.App;
using Android.Runtime;
using Avalonia;
using Avalonia.Android;
using LearnCrossPlatfrom.Android.Services;
using LearnCrossPlatfrom.Services;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI.Avalonia;

namespace LearnCrossPlatfrom.Android
{
    [Application]
    public class Application : AvaloniaAndroidApplication<App>
    {
        protected Application(nint javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {
        }

        protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
        {
            App.Services.AddSingleton<IStorageService>(new AndroidStorageService());
            return base.CustomizeAppBuilder(builder)
            .WithInterFont()
            .UseReactiveUI();
        }
    }
}
