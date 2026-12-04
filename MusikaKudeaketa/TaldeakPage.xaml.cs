using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/**
 * Taldeak pantaila.
 * Ezkerrean taldeen zerrenda eta eskuinean aukeratutako taldearen datuak, kideak eta diskoak.
 */
public partial class TaldeakPage : ContentPage
{
    /**
     * Beste pantaila batetik zein talde aukeratu behar den adierazten du.
     */
    public static int? HautatzekoId;

    /**
     * Une honetan aukeratuta dagoen taldea.
     */
    Taldea? taldea;

    /**
     * Pantaila hasieratzen du.
     */
    public TaldeakPage()
    {
        InitializeComponent();
    }

    /**
     * Pantaila agertzen den bakoitzean zerrenda berriz kargatzen du.
     */
    protected override void OnAppearing()
    {
        base.OnAppearing();
        Berritu();
    }

    /**
     * Taldeen zerrenda datu-basetik kargatzen du eta aukeratutako taldea mantentzen saiatzen da.
     */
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

    /**
     * Zerrendan talde bat aukeratzean bere datuak erakusten ditu.
     */
    void TaldeaAukeratu(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Taldea t) return;
        taldea = t;
        TaldeaErakutsi();
    }

    /**
     * Aukeratutako taldearen datuak, kideak, gehitu daitezkeen musikariak eta diskoak erakusten ditu.
     */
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

    /**
     * Talde berria sortzeko formularioa irekitzen du.
     */
    async void TaldeBerria(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new TaldeFormPage());
    }

    /**
     * Aukeratutako taldea editatzeko formularioa irekitzen du.
     */
    async void TaldeaEditatu(object? sender, EventArgs e)
    {
        if (taldea == null) return;
        await Navigation.PushAsync(new TaldeFormPage(taldea));
    }

    /**
     * Berrespena eskatu ondoren taldea ezabatzen du. Diskoak baditu, errorea erakusten du.
     */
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

    /**
     * Kide baten gainean klik egitean bere Musikaria pantaila irekitzen du.
     */
    async void KideaAukeratu(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Musikaria musikaria) return;
        KideZerrenda.SelectedItem = null;
        await Navigation.PushAsync(new MusikariaPage(musikaria));
    }

    /**
     * Musikaria taldetik kentzen du (musikaria ez da ezabatzen).
     */
    async void KideaKendu(object? sender, EventArgs e)
    {
        if (taldea == null || (sender as Button)?.BindingContext is not Musikaria m) return;
        if (!await DisplayAlertAsync("Kendu", $"{m.IzenOsoa} taldetik kendu nahi duzu?", "Bai", "Ez")) return;
        Datuak.KideaKendu(taldea, m);
        TaldeaErakutsi();
    }

    /**
     * Desplegablean aukeratutako musikaria taldean sartzen du (N:M erlazioa).
     */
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

    /**
     * Musikari berria sortzeko formularioa irekitzen du; taldean automatikoki sartuko da.
     */
    async void MusikariBerria(object? sender, EventArgs e)
    {
        if (taldea == null) return;
        await Navigation.PushAsync(new MusikariaFormPage(null, taldea));
    }
}
