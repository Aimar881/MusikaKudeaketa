using System.Globalization;
using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/// <summary>
/// Diskoa sortzeko edo editatzeko formularioa.
/// </summary>
public partial class DiskoFormPage : ContentPage
{
    /// <summary>
    /// Editatzen ari den diskoa. null bada, disko berria da.
    /// </summary>
    readonly Diskoa? editatzekoa;

    /// <summary>
    /// diskoa pasatzen bada editatzeko moduan irekitzen da, bestela disko berria sortzeko.
    /// </summary>
    public DiskoFormPage(Diskoa? diskoa = null)
    {
        InitializeComponent();
        editatzekoa = diskoa;

        var taldeak = Datuak.Taldeak();
        TaldePicker.ItemsSource = taldeak;
        DataPicker.MaximumDate = DateTime.Today;
        DataPicker.Date = DateTime.Today;

        if (diskoa != null)
        {
            Title = GoiburuaLabel.Text = "Diskoa editatu";
            TaldePicker.SelectedItem = taldeak.FirstOrDefault(t => t.Id == diskoa.TaldeaId);
            IzenburuaEntry.Text = diskoa.Izenburua;
            DataPicker.Date = diskoa.ArgitalpenData;
            GeneroaEntry.Text = diskoa.Generoa;
            PuntuazioaEntry.Text = diskoa.Puntuazioa.ToString("0.0", CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    /// Datuak balioztatzen ditu: taldea nahitaezkoa, data ez da etorkizunekoa izan behar
    /// eta puntuazioa 0 eta 10 artekoa. Gero diskoa sortu edo eguneratu egiten du.
    /// </summary>
    async void Gorde(object? sender, EventArgs e)
    {
        if (TaldePicker.SelectedItem is not Taldea taldea)
        {
            await DisplayAlertAsync("Errorea", "Musika-talde bat aukeratu behar da", "Ados");
            return;
        }
        string izenburua = IzenburuaEntry.Text?.Trim() ?? "";
        if (izenburua == "")
        {
            await DisplayAlertAsync("Errorea", "Izenburua falta da", "Ados");
            return;
        }
        DateTime data = DataPicker.Date ?? DateTime.Today;
        if (data > DateTime.Today)
        {
            await DisplayAlertAsync("Errorea", "Argitalpen-data ezin da etorkizunekoa izan", "Ados");
            return;
        }
        string testua = (PuntuazioaEntry.Text ?? "").Replace(',', '.');
        if (!double.TryParse(testua, NumberStyles.Float, CultureInfo.InvariantCulture, out double puntuazioa)
            || puntuazioa < 0 || puntuazioa > 10)
        {
            await DisplayAlertAsync("Errorea", "Puntuazioa 0 eta 10 artekoa izan behar da", "Ados");
            return;
        }

        var diskoa = editatzekoa ?? new Diskoa();
        diskoa.Izenburua = izenburua;
        diskoa.ArgitalpenData = data;
        diskoa.TaldeaId = taldea.Id;
        diskoa.Generoa = GeneroaEntry.Text?.Trim() ?? "";
        diskoa.Puntuazioa = puntuazioa;

        if (editatzekoa == null) Datuak.DiskoaGehitu(diskoa);
        else Datuak.DiskoaEguneratu(diskoa);

        DiskoakPage.HautatzekoId = diskoa.Id;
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
