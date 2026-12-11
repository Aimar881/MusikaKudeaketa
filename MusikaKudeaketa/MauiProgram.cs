using Microsoft.Extensions.Logging;

namespace MusikaKudeaketa
{
    /// <summary>
    /// Aplikazioaren konfigurazioa: letra-tipoak eta erregistroak (logging).
    /// </summary>
    public static class MauiProgram
    {
        /// <summary>
        /// MAUI aplikazioa sortzen eta konfiguratzen du.
        /// </summary>
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
