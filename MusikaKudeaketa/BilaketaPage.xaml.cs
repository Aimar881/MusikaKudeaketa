using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/// <summary>
/// Bilaketa pantaila: diskoen, taldeen, musikarien, abestien eta generoen artean bilatzen du.
/// </summary>
public partial class BilaketaPage : ContentPage
{
    /// <summary>
    /// Pantaila hasieratzen du.
    /// </summary>
    public BilaketaPage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Pantaila agertzen denean bilaketa exekutatzen du (testu hutsarekin dena erakusten da).
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        Bilatu(null, EventArgs.Empty);
    }

    /// <summary>
    /// Aukeratutako motaren eta idatzitako testuaren arabera bilatzen du eta emaitzak zerrendan jartzen ditu.
    /// </summary>
    void Bilatu(object? sender, EventArgs e)
    {
        var emaitzak = Datuak.Bilatu(MotaPicker.SelectedIndex, TestuaEntry.Text ?? "");
        EmaitzaZerrenda.ItemsSource = emaitzak;
        KopuruaLabel.Text = $"{emaitzak.Count} emaitza · egin klik emaitza batean xehetasunak ikusteko";
    }

    /// <summary>
    /// Emaitza batean klik egitean: musikaria bada bere fitxa irekitzen du;
    /// diskoa bada Diskoak pantailara joaten da eta taldea bada Taldeak pantailara.
    /// </summary>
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
