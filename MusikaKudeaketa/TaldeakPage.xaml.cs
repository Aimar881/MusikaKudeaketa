using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/// <summary>
/// Taldeak pantaila.
/// Ezkerrean taldeen zerrenda eta eskuinean aukeratutako taldearen datuak, kideak eta diskoak.
/// </summary>
public partial class TaldeakPage : ContentPage
{
    /// <summary>
    /// Beste pantaila batetik zein talde aukeratu behar den adierazten du.
    /// </summary>
    public static int? HautatzekoId;

    /// <summary>
    /// Une honetan aukeratuta dagoen taldea.
    /// </summary>
    Taldea? taldea;

    /// <summary>
    /// Pantaila hasieratzen du.
    /// </summary>
    public TaldeakPage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Pantaila agertzen den bakoitzean zerrenda berriz kargatzen du.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        Berritu();
    }

    /// <summary>
    /// Taldeen zerrenda datu-basetik kargatzen du eta aukeratutako taldea mantentzen saiatzen da.
    /// </summary>
    void Berritu()
    {
        int? id = HautatzekoId ?? taldea?.Id;
        HautatzekoId = null;
        var zerrenda = Datuak.Taldeak();
        TaldeZerrenda.ItemsSource = zerrenda;
        taldea = zerrenda.FirstOrDefault(t => t.Id == id);
        TaldeZerrenda.SelectedItem = taldea;
        TaldeaErakutsi();
    }

    /// <summary>
    /// Zerrendan talde bat aukeratzean bere datuak erakusten ditu.
    /// </summary>
    void TaldeaAukeratu(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Taldea t) return;
        taldea = t;
        TaldeaErakutsi();
    }

    /// <summary>
    /// Aukeratutako taldearen datuak, kideak, gehitu daitezkeen musikariak eta diskoak erakusten ditu.
    /// </summary>
    void TaldeaErakutsi()
    {
        HutsaLabel.IsVisible = taldea == null;
        XehetasunPanela.IsVisible = taldea != null;
        if (taldea == null) return;

        IzenaLabel.Text = taldea.Izena;
        HerrialdeaLabel.Text = taldea.Herrialdea;
        UrteaLabel.Text = taldea.SortzeUrtea.ToString();
        GeneroaLabel.Text = taldea.Generoa;
        KideZerrenda.ItemsSource = Datuak.Kideak(taldea);
        EzKidePicker.ItemsSource = Datuak.EzKideak(taldea);
        EzKidePicker.SelectedItem = null;
        TaldeDiskoZerrenda.ItemsSource = Datuak.TaldearenDiskoak(taldea);
    }

    /// <summary>
    /// Talde berria sortzeko formularioa irekitzen du.
    /// </summary>
    async void TaldeBerria(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new TaldeFormPage());
    }

    /// <summary>
    /// Aukeratutako taldea editatzeko formularioa irekitzen du.
    /// </summary>
    async void TaldeaEditatu(object? sender, EventArgs e)
    {
        if (taldea == null) return;
        await Navigation.PushAsync(new TaldeFormPage(taldea));
    }

    /// <summary>
    /// Berrespena eskatu ondoren taldea ezabatzen du. Diskoak baditu, errorea erakusten du.
    /// </summary>
    async void TaldeaEzabatu(object? sender, EventArgs e)
    {
        if (taldea == null) return;
        if (!await DisplayAlertAsync("Ezabatu", $"\"{taldea.Izena}\" ezabatu nahi duzu?", "Bai", "Ez")) return;
        if (!Datuak.TaldeaEzabatu(taldea))
        {
            await DisplayAlertAsync("Errorea", "Taldeak diskoak ditu. Ezabatu diskoak lehenengo.", "Ados");
            return;
        }
        taldea = null;
        Berritu();
    }

    /// <summary>
    /// Kide baten gainean klik egitean bere Musikaria pantaila irekitzen du.
    /// </summary>
    async void KideaAukeratu(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Musikaria musikaria) return;
        KideZerrenda.SelectedItem = null;
        await Navigation.PushAsync(new MusikariaPage(musikaria));
    }

    /// <summary>
    /// Musikaria taldetik kentzen du (musikaria ez da ezabatzen).
    /// </summary>
    async void KideaKendu(object? sender, EventArgs e)
    {
        if (taldea == null || (sender as Button)?.BindingContext is not Musikaria m) return;
        if (!await DisplayAlertAsync("Kendu", $"{m.IzenOsoa} taldetik kendu nahi duzu?", "Bai", "Ez")) return;
        Datuak.KideaKendu(taldea, m);
        TaldeaErakutsi();
    }

    /// <summary>
    /// Desplegablean aukeratutako musikaria taldean sartzen du (N:M erlazioa).
    /// </summary>
    async void KideaGehitu(object? sender, EventArgs e)
    {
        if (taldea == null) return;
        if (EzKidePicker.SelectedItem is not Musikaria m)
        {
            await DisplayAlertAsync("Errorea", "Aukeratu musikari bat", "Ados");
            return;
        }
        Datuak.KideaGehitu(taldea, m);
        TaldeaErakutsi();
    }

    /// <summary>
    /// Musikari berria sortzeko formularioa irekitzen du; taldean automatikoki sartuko da.
    /// </summary>
    async void MusikariBerria(object? sender, EventArgs e)
    {
        if (taldea == null) return;
        await Navigation.PushAsync(new MusikariaFormPage(null, taldea));
    }
}
