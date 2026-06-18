using Android.App;
using Android.Content.PM;
using Android.OS;
using Avalonia.Android;

namespace LearnCrossPlatfrom.Android
{
    [Activity(
        Label = "LearnCrossPlatfrom.Android",
        Theme = "@style/MyTheme.NoActionBar",
        Icon = "@drawable/icon",
        MainLauncher = true,
        ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
    public class MainActivity : AvaloniaMainActivity
    {
        
    }
}
