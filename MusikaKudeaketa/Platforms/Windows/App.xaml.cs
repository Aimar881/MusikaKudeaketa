using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MusikaKudeaketa.WinUI
{
    /// <summary>
    /// Windows plataformako aplikazioaren klasea.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Aplikazioa hasieratzen du.
        /// </summary>
        public App()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// MAUI aplikazioa sortzen du MauiProgram-en konfigurazioarekin.
        /// </summary>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }

}
