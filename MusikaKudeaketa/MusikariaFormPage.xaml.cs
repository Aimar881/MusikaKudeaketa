using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/// <summary>
/// Musikaria sortzeko edo editatzeko formularioa.
/// </summary>
public partial class MusikariaFormPage : ContentPage
{
    /// <summary>
    /// Editatzen ari den musikaria. null bada, musikari berria da.
    /// </summary>
    readonly Musikaria? editatzekoa;
    /// <summary>
    /// Musikari berria talde honetan sartuko da (aukerakoa).
    /// </summary>
    readonly Taldea? taldea;

    /// <summary>
    /// musikaria pasatzen bada editatzeko moduan irekitzen da; taldea pasatzen bada, musikari berria talde horretan sartuko da.
    /// </summary>
    public MusikariaFormPage(Musikaria? musikaria = null, Taldea? taldea = null)
    {
        InitializeComponent();
        editatzekoa = musikaria;
        this.taldea = taldea;

        DataPicker.MaximumDate = DateTime.Today;
        DataPicker.Date = new DateTime(1990, 1, 1);

        if (musikaria != null)
        {
            Title = GoiburuaLabel.Text = "Musikaria editatu";
            IzenaEntry.Text = musikaria.Izena;
            AbizenakEntry.Text = musikaria.Abizenak;
            DataPicker.Date = musikaria.JaiotzeData;
            NazionalitateaEntry.Text = musikaria.Nazionalitatea;
            InstrumentuaEntry.Text = musikaria.Instrumentua;
        }
    }

    /// <summary>
    /// Izena, abizenak eta jaiotze-data (ez etorkizunekoa) balioztatzen ditu eta musikaria gordetzen du.
    /// </summary>
    async void Gorde(object? sender, EventArgs e)
    {
        string izena = IzenaEntry.Text?.Trim() ?? "";
        string abizenak = AbizenakEntry.Text?.Trim() ?? "";
        if (izena == "" || abizenak == "")
        {
            await DisplayAlertAsync("Errorea", "Izena eta abizenak beharrezkoak dira", "Ados");
            return;
        }
        DateTime data = DataPicker.Date ?? DateTime.Today;
        if (data > DateTime.Today)
        {
            await DisplayAlertAsync("Errorea", "Jaiotze-data ezin da etorkizunekoa izan", "Ados");
            return;
        }

        var m = editatzekoa ?? new Musikaria();
        m.Izena = izena;
        m.Abizenak = abizenak;
        m.JaiotzeData = data;
        m.Nazionalitatea = NazionalitateaEntry.Text?.Trim() ?? "";
        m.Instrumentua = InstrumentuaEntry.Text?.Trim() ?? "";

        if (editatzekoa == null)
        {
            Datuak.MusikariaGehitu(m);
            if (taldea != null) Datuak.KideaGehitu(taldea, m);
        }
        else
        {
            Datuak.MusikariaEguneratu(m);
        }

        await Navigation.PopAsync();
    }

    /// <summary>
    /// Aldaketak gorde gabe atzera egiten du.
    /// </summary>
    async void Utzi(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
