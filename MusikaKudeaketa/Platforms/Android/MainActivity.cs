using Android.App;
using Android.Content.PM;
using Android.OS;

namespace MusikaKudeaketa
{
    /// <summary>
    /// Androideko jarduera nagusia: MAUI aplikazioa hemen hasten da.
    /// </summary>
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
    }
}
