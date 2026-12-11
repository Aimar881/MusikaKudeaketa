using Android.App;
using Android.Runtime;

namespace MusikaKudeaketa
{
    /// <summary>
    /// Androideko aplikazioaren sarrera-puntua.
    /// </summary>
    [Application]
    public class MainApplication : MauiApplication
    {
        /// <summary>
        /// Aplikazioa Androiden sistemak sortzen du.
        /// </summary>
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        /// <summary>
        /// MAUI aplikazioa sortzen du MauiProgram-en konfigurazioarekin.
        /// </summary>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
