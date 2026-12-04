using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/**
 * Musikari guztien zerrenda. Klik eginez bere fitxa irekitzen da.
 */
public partial class MusikariakPage : ContentPage
{
    /**
     * Pantaila hasieratzen du.
     */
    public MusikariakPage()
    {
        InitializeComponent();
    }

    /**
     * Pantaila agertzen den bakoitzean zerrenda berriz kargatzen du, izenaren arabera ordenatuta.
     */
    protected override void OnAppearing()
    {
        base.OnAppearing();
        MusikariZerrenda.ItemsSource = Datuak.Musikariak().OrderBy(m => m.Izena).ToList();
    }

    /**
     * Musikari baten gainean klik egitean bere Musikaria pantaila irekitzen du.
     */
    async void MusikariaAukeratu(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Musikaria m) return;
        MusikariZerrenda.SelectedItem = null;
        await Navigation.PushAsync(new MusikariaPage(m));
    }

    /**
     * Musikari berria sortzeko formularioa irekitzen du.
     */
    async void MusikariBerria(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new MusikariaFormPage());
    }
}
