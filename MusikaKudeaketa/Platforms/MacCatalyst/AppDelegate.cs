using Foundation;

namespace MusikaKudeaketa
{
    /// <summary>
    /// MacCatalyst plataformako aplikazioaren delegatua.
    /// </summary>
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        /// <summary>
        /// MAUI aplikazioa sortzen du MauiProgram-en konfigurazioarekin.
        /// </summary>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
