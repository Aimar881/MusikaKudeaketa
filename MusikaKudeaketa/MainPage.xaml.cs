namespace MusikaKudeaketa
{
    /// <summary>
    /// MAUI txantiloiak sortutako hasierako orria (kontagailua).
    /// Ez da erabiltzen: nabigazioa AppShell-ek kudeatzen du.
    /// </summary>
    public partial class MainPage : ContentPage
    {
        /// <summary>
        /// Botoia zenbat aldiz sakatu den.
        /// </summary>
        int count = 0;

        /// <summary>
        /// Orria hasieratzen du.
        /// </summary>
        public MainPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Botoia sakatzean kontagailua handitzen du eta testua eguneratzen du.
        /// </summary>
        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }
}
