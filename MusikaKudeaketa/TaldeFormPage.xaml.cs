using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/// <summary>
/// Taldea sortzeko edo editatzeko formularioa.
/// </summary>
public partial class TaldeFormPage : ContentPage
{
    /// <summary>
    /// Editatzen ari den taldea. null bada, talde berria da.
    /// </summary>
    readonly Taldea? editatzekoa;

    /// <summary>
    /// taldea pasatzen bada editatzeko moduan irekitzen da, bestela talde berria sortzeko.
    /// </summary>
    public TaldeFormPage(Taldea? taldea = null)
    {
        InitializeComponent();
        editatzekoa = taldea;

        if (taldea != null)
        {
            Title = GoiburuaLabel.Text = "Taldea editatu";
            IzenaEntry.Text = taldea.Izena;
            HerrialdeaEntry.Text = taldea.Herrialdea;
            UrteaEntry.Text = taldea.SortzeUrtea.ToString();
            GeneroaEntry.Text = taldea.Generoa;
        }
    }

    /// <summary>
    /// Izena eta sortze-urtea (1900 eta oraingo urtea artean) balioztatzen ditu eta taldea gordetzen du.
    /// </summary>
    async void Gorde(object? sender, EventArgs e)
    {
        string izena = IzenaEntry.Text?.Trim() ?? "";
        if (izena == "")
        {
            await DisplayAlertAsync("Errorea", "Izena falta da", "Ados");
            return;
        }
        if (!int.TryParse(UrteaEntry.Text, out int urtea) || urtea < 1900 || urtea > DateTime.Today.Year)
        {
            await DisplayAlertAsync("Errorea", $"Sortze-urtea 1900 eta {DateTime.Today.Year} artekoa izan behar da", "Ados");
            return;
        }

        var taldea = editatzekoa ?? new Taldea();
        taldea.Izena = izena;
        taldea.Herrialdea = HerrialdeaEntry.Text?.Trim() ?? "";
        taldea.SortzeUrtea = urtea;
        taldea.Generoa = GeneroaEntry.Text?.Trim() ?? "";

        if (editatzekoa == null) Datuak.TaldeaGehitu(taldea);
        else Datuak.TaldeaEguneratu(taldea);

        TaldeakPage.HautatzekoId = taldea.Id;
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
