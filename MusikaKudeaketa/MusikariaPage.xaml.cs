using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/**
 * Musikari baten fitxa: bere datuak eta parte hartu duen taldeak.
 */
public partial class MusikariaPage : ContentPage
{
    /**
     * Erakusten ari den musikaria.
     */
    Musikaria musikaria;

    /**
     * Fitxa erakutsi beharreko musikariarekin hasieratzen da.
     */
    public MusikariaPage(Musikaria m)
    {
        InitializeComponent();
        musikaria = m;
    }

    /**
     * Musikaria datu-basetik berriz kargatzen du (editatu ostean aldaketak ikusteko).
     * Ezabatuta badago, atzera egiten du.
     */
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var berria = Datuak.MusikariaLortu(musikaria.Id);
        if (berria == null)
        {
            await Navigation.PopAsync();
            return;
        }
        musikaria = berria;

        Title = musikaria.IzenOsoa;
        IzenOsoaLabel.Text = musikaria.IzenOsoa;
        AvatarBorder.BackgroundColor = musikaria.Kolorea;
        AvatarLabel.Text = musikaria.Inizialak;
        IzenaLabel.Text = musikaria.Izena;
        AbizenakLabel.Text = musikaria.Abizenak;
        DataLabel.Text = musikaria.JaiotzeData.ToString("yyyy-MM-dd");
        NazionalitateaLabel.Text = musikaria.Nazionalitatea;
        InstrumentuaLabel.Text = musikaria.Instrumentua;
        TaldeZerrenda.ItemsSource = Datuak.MusikariarenTaldeak(musikaria);
    }

    /**
     * Musikaria editatzeko formularioa irekitzen du.
     */
    async void Editatu(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new MusikariaFormPage(musikaria));
    }

    /**
     * Berrespena eskatu ondoren musikaria eta bere talde-loturak ezabatzen ditu.
     */
    async void Ezabatu(object? sender, EventArgs e)
    {
        if (!await DisplayAlertAsync("Ezabatu", $"{musikaria.IzenOsoa} ezabatu nahi duzu? Talde guztietatik kenduko da.", "Bai", "Ez")) return;
        Datuak.MusikariaEzabatu(musikaria);
        await Navigation.PopAsync();
    }
}
