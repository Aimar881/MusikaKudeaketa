using MusikaKudeaketa.Modeloak;

namespace MusikaKudeaketa;

/**
 * Hasiera pantaila: datu-baseko estatistikak erakusten ditu.
 */
public partial class HasieraPage : ContentPage
{
    /**
     * Pantaila hasieratzen du.
     */
    public HasieraPage()
    {
        InitializeComponent();
    }

    /**
     * Pantaila agertzen den bakoitzean estatistikak berriz kargatzen ditu.
     */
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
