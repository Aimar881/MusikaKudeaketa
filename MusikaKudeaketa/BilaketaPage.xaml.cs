using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/**
 * Bilaketa pantaila: diskoen, taldeen, musikarien, abestien eta generoen artean bilatzen du.
 */
public partial class BilaketaPage : ContentPage
{
    /**
     * Pantaila hasieratzen du.
     */
    public BilaketaPage()
    {
        InitializeComponent();
    }

    /**
     * Pantaila agertzen denean bilaketa exekutatzen du (testu hutsarekin dena erakusten da).
     */
    protected override void OnAppearing()
    {
        base.OnAppearing();
        Bilatu(null, EventArgs.Empty);
    }

    /**
     * Aukeratutako motaren eta idatzitako testuaren arabera bilatzen du eta emaitzak zerrendan jartzen ditu.
     */
    void Bilatu(object? sender, EventArgs e)
    {
        var emaitzak = Datuak.Bilatu(MotaPicker.SelectedIndex, TestuaEntry.Text ?? "");
        EmaitzaZerrenda.ItemsSource = emaitzak;
        KopuruaLabel.Text = $"{emaitzak.Count} emaitza · egin klik emaitza batean xehetasunak ikusteko";
    }

    /**
     * Emaitza batean klik egitean: musikaria bada bere fitxa irekitzen du;
     * diskoa bada Diskoak pantailara joaten da eta taldea bada Taldeak pantailara.
     */
    async void EmaitzaAukeratu(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Emaitza emaitza) return;
        EmaitzaZerrenda.SelectedItem = null;

        if (emaitza.Musikaria != null)
        {
            await Navigation.PushAsync(new MusikariaPage(emaitza.Musikaria));
        }
        else if (emaitza.DiskoaId != null)
        {
            DiskoakPage.HautatzekoId = emaitza.DiskoaId;
            await Shell.Current.GoToAsync("//Diskoak");
        }
        else if (emaitza.TaldeaId != null)
        {
            TaldeakPage.HautatzekoId = emaitza.TaldeaId;
            await Shell.Current.GoToAsync("//Taldeak");
        }
    }
}
