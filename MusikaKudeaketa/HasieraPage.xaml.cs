using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/// <summary>
/// Hasiera pantaila: datu-baseko estatistikak erakusten ditu.
/// </summary>
public partial class HasieraPage : ContentPage
{
    /// <summary>
    /// Pantaila hasieratzen du.
    /// </summary>
    public HasieraPage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Pantaila agertzen den bakoitzean estatistikak berriz kargatzen ditu.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        var e = Datuak.Estatistikak();
        DiskoKopurua.Text = e.Diskoak.ToString();
        TaldeKopurua.Text = e.Taldeak.ToString();
        MusikariKopurua.Text = e.Musikariak.ToString();
        AbestiKopurua.Text = e.Abestiak.ToString();
        BatezbestekoaLabel.Text = $"★ {e.Batezbestekoa:0.0}";
        OnenaLabel.Text = e.Onena;
        LuzeenaLabel.Text = e.Luzeena;
    }
}
