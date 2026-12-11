using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/// <summary>
/// Diskoak pantaila.
/// Ezkerrean diskoen zerrenda eta eskuinean aukeratutako diskoaren datuak eta abestiak (gehitu, editatu, ezabatu).
/// </summary>
public partial class DiskoakPage : ContentPage
{
    /// <summary>
    /// Beste pantaila batetik (bilaketa, disko berria) zein disko aukeratu behar den adierazten du.
    /// </summary>
    public static int? HautatzekoId;

    /// <summary>
    /// Une honetan aukeratuta dagoen diskoa.
    /// </summary>
    Diskoa? diskoa;
    /// <summary>
    /// Une honetan aukeratuta dagoen abestia.
    /// </summary>
    Abestia? abestia;

    /// <summary>
    /// Pantaila hasieratzen du.
    /// </summary>
    public DiskoakPage()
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
    /// Diskoen zerrenda datu-basetik kargatzen du eta aukeratutako diskoa mantentzen saiatzen da.
    /// </summary>
    void Berritu()
    {
        int? id = HautatzekoId ?? diskoa?.Id;
        HautatzekoId = null;
        var zerrenda = Datuak.Diskoak();
        DiskoZerrenda.ItemsSource = zerrenda;
        diskoa = zerrenda.FirstOrDefault(d => d.Id == id);
        DiskoZerrenda.SelectedItem = diskoa;
        DiskoaErakutsi();
    }

    /// <summary>
    /// Zerrendan disko bat aukeratzean bere datuak erakusten ditu.
    /// </summary>
    void DiskoaAukeratu(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Diskoa d) return;
        diskoa = d;
        DiskoaErakutsi();
    }

    /// <summary>
    /// Aukeratutako diskoaren datuak eta abestiak erakusten ditu.
    /// Diskorik ez badago, xehetasun-panela ezkutatzen da.
    /// </summary>
    void DiskoaErakutsi()
    {
        abestia = null;
        AbestiIzena.Text = AbestiIraupena.Text = AbestiPista.Text = "";
        HutsaLabel.IsVisible = diskoa == null;
        XehetasunPanela.IsVisible = diskoa != null;
        if (diskoa == null) return;

        IzenburuaLabel.Text = diskoa.Izenburua;
        IrudiBorder.BackgroundColor = diskoa.Kolorea;
        IrudiLabel.Text = diskoa.Inizala;
        TaldeaLabel.Text = diskoa.TaldeIzena;
        DataLabel.Text = diskoa.ArgitalpenData.ToString("yyyy-MM-dd");
        GeneroaLabel.Text = diskoa.Generoa;
        IraupenaLabel.Text = Datuak.Iraupena(diskoa);
        PuntuazioaLabel.Text = diskoa.PuntuazioTestua;
        AbestiZerrenda.ItemsSource = Datuak.Abestiak(diskoa);
    }

    /// <summary>
    /// Disko berria sortzeko formularioa irekitzen du.
    /// </summary>
    async void DiskoBerria(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new DiskoFormPage());
    }

    /// <summary>
    /// Aukeratutako diskoa editatzeko formularioa irekitzen du.
    /// </summary>
    async void DiskoaEditatu(object? sender, EventArgs e)
    {
        if (diskoa == null) return;
        await Navigation.PushAsync(new DiskoFormPage(diskoa));
    }

    /// <summary>
    /// Berrespena eskatu ondoren diskoa eta bere abestiak ezabatzen ditu.
    /// </summary>
    async void DiskoaEzabatu(object? sender, EventArgs e)
    {
        if (diskoa == null) return;
        if (!await DisplayAlertAsync("Ezabatu", $"\"{diskoa.Izenburua}\" eta bere abestiak ezabatu nahi dituzu?", "Bai", "Ez")) return;
        Datuak.DiskoaEzabatu(diskoa);
        diskoa = null;
        Berritu();
    }

    /// <summary>
    /// Abesti bat aukeratzean bere datuak formularioan jartzen ditu editatzeko.
    /// </summary>
    void AbestiaAukeratu(object? sender, SelectionChangedEventArgs e)
    {
        abestia = e.CurrentSelection.FirstOrDefault() as Abestia;
        if (abestia == null) return;
        AbestiIzena.Text = abestia.Izena;
        AbestiIraupena.Text = abestia.Iraupena;
        AbestiPista.Text = abestia.PistaZenbakia.ToString();
    }

    /// <summary>
    /// Formularioko datuak balioztatzen ditu (izena, iraupena mm:ss formatuan, pista zenbakia ez errepikatua)
    /// eta abestian gordetzen ditu. Errorerik badago false itzultzen du.
    /// </summary>
    async Task<bool> AbestiaBete(Abestia a)
    {
        string izena = AbestiIzena.Text?.Trim() ?? "";
        if (izena == "")
        {
            await DisplayAlertAsync("Errorea", "Abestiaren izena falta da", "Ados");
            return false;
        }
        if (!Denbora.Aztertu(AbestiIraupena.Text, out int segundoak))
        {
            await DisplayAlertAsync("Errorea", "Iraupena mm:ss formatuan idatzi (adib. 03:45)", "Ados");
            return false;
        }
        if (!int.TryParse(AbestiPista.Text, out int pista) || pista < 1)
        {
            await DisplayAlertAsync("Errorea", "Pista zenbakia 1 edo handiagoa izan behar da", "Ados");
            return false;
        }
        if (Datuak.PistaErabilita(diskoa!.Id, pista, a.Id))
        {
            await DisplayAlertAsync("Errorea", "Pista zenbaki hori diskoan erabilita dago", "Ados");
            return false;
        }

        a.Izena = izena;
        a.Segundoak = segundoak;
        a.PistaZenbakia = pista;
        return true;
    }

    /// <summary>
    /// Abesti berria gehitzen dio aukeratutako diskoari.
    /// </summary>
    async void AbestiaGehitu(object? sender, EventArgs e)
    {
        if (diskoa == null) return;
        var berria = new Abestia { DiskoaId = diskoa.Id };
        if (!await AbestiaBete(berria)) return;
        Datuak.AbestiaGehitu(berria);
        DiskoaErakutsi();
    }

    /// <summary>
    /// Aukeratutako abestiaren aldaketak gordetzen ditu.
    /// </summary>
    async void AbestiaEditatu(object? sender, EventArgs e)
    {
        if (diskoa == null || abestia == null)
        {
            await DisplayAlertAsync("Errorea", "Aukeratu abesti bat zerrendan", "Ados");
            return;
        }
        if (!await AbestiaBete(abestia)) return;
        Datuak.AbestiaEguneratu(abestia);
        DiskoaErakutsi();
    }

    /// <summary>
    /// Berrespena eskatu ondoren abestia ezabatzen du.
    /// </summary>
    async void AbestiaEzabatu(object? sender, EventArgs e)
    {
        if (diskoa == null || abestia == null)
        {
            await DisplayAlertAsync("Errorea", "Aukeratu abesti bat zerrendan", "Ados");
            return;
        }
        if (!await DisplayAlertAsync("Ezabatu", $"\"{abestia.Izena}\" ezabatu nahi duzu?", "Bai", "Ez")) return;
        Datuak.AbestiaEzabatu(abestia);
        DiskoaErakutsi();
    }
}
