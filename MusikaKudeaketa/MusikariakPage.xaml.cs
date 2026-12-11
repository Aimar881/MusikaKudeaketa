using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/// <summary>
/// Musikari guztien zerrenda. Klik eginez bere fitxa irekitzen da.
/// </summary>
public partial class MusikariakPage : ContentPage
{
    /// <summary>
    /// Pantaila hasieratzen du.
    /// </summary>
    public MusikariakPage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Pantaila agertzen den bakoitzean zerrenda berriz kargatzen du, izenaren arabera ordenatuta.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        MusikariZerrenda.ItemsSource = Datuak.Musikariak().OrderBy(m => m.Izena).ToList();
    }

    /// <summary>
    /// Musikari baten gainean klik egitean bere Musikaria pantaila irekitzen du.
    /// </summary>
    async void MusikariaAukeratu(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Musikaria m) return;
        MusikariZerrenda.SelectedItem = null;
        await Navigation.PushAsync(new MusikariaPage(m));
    }

    /// <summary>
    /// Musikari berria sortzeko formularioa irekitzen du.
    /// </summary>
    async void MusikariBerria(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new MusikariaFormPage());
    }
}
