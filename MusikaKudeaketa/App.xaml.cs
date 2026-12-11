using Microsoft.Extensions.DependencyInjection;

namespace MusikaKudeaketa
{
    /// <summary>
    /// Aplikazioaren klase nagusia: aplikazioa hasieratzen du eta leiho nagusia sortzen du.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Aplikazioa hasieratzen du.
        /// </summary>
        public App()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Leiho nagusia sortzen du, AppShell nabigazioarekin.
        /// </summary>
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}