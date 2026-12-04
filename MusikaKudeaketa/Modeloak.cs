using Microsoft.Maui.Graphics;
using SQLite;

namespace MusikaKudeaketa.Modeloak;

/**
 * Musikari baten datuak (taula: Musikaria).
 * IzenOsoa, Azpitestua, Inizialak eta Kolorea kalkulatuak dira, ez dira datu-basean gordetzen.
 */
public class Musikaria
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Izena { get; set; } = "";
    public string Abizenak { get; set; } = "";
    public DateTime JaiotzeData { get; set; }
    public string Nazionalitatea { get; set; } = "";
    public string Instrumentua { get; set; } = "";
    public string IzenOsoa => $"{Izena} {Abizenak}";
    public string Azpitestua => $"{Instrumentua} · {Nazionalitatea}";
    public string Inizialak => ((Izena.Length > 0 ? Izena[..1] : "") + (Abizenak.Length > 0 ? Abizenak[..1] : "")).ToUpper();
    public Color Kolorea => Itxura.Kolorea(IzenOsoa);
}

/**
 * Musika-talde baten datuak (taula: Taldea).
 */
public class Taldea
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Izena { get; set; } = "";
    public string Herrialdea { get; set; } = "";
    public int SortzeUrtea { get; set; }
    public string Generoa { get; set; } = "";
    public string Azpitestua => $"{Herrialdea} · {SortzeUrtea} · {Generoa}";
}

/**
 * Taldeen eta musikarien arteko N:M erlazioa (taula tartekaria).
 * Erregistro bakoitzak talde bat eta musikari bat lotzen ditu.
 */
public class TaldeMusikaria
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public int TaldeaId { get; set; }
    public int MusikariaId { get; set; }
}

/**
 * Disko baten datuak (taula: Diskoa).
 * TaldeaId-k diskoa zein talderi dagokion adierazten du.
 */
public class Diskoa
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Izenburua { get; set; } = "";
    public DateTime ArgitalpenData { get; set; }
    public int TaldeaId { get; set; }
    public string Generoa { get; set; } = "";
    public double Puntuazioa { get; set; }

    [Ignore]
    public string TaldeIzena { get; set; } = "";
    public string Azpitestua => $"{ArgitalpenData.Year} · {Generoa} · {Puntuazioa:0.0}/10";
    public string Inizala => Itxura.Inizala(Izenburua);
    public Color Kolorea => Itxura.Kolorea(Izenburua);
    public string Izarrak => Itxura.Izarrak(Puntuazioa);
    public string PuntuazioTestua => $"{Itxura.Izarrak(Puntuazioa)}  {Puntuazioa:0.0}";
}

/**
 * Disko bateko abesti baten datuak (taula: Abestia).
 * Iraupena segundotan gordetzen da.
 */
public class Abestia
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public int DiskoaId { get; set; }
    public string Izena { get; set; } = "";
    public int Segundoak { get; set; }
    public int PistaZenbakia { get; set; }
    public string Iraupena => Denbora.Formatu(Segundoak);
}

/**
 * Bilaketaren emaitza bakar bat.
 * Ez da taula bat, zerrendan erakusteko soilik erabiltzen da.
 */
public class Emaitza
{
    public string Mota { get; set; } = "";
    public string Izenburua { get; set; } = "";
    public string Xehetasuna { get; set; } = "";
    public Musikaria? Musikaria { get; set; }
    public int? DiskoaId { get; set; }
    public int? TaldeaId { get; set; }
    public string Inizalak { get; set; } = "";
    public Color Kolorea { get; set; } = Colors.Gray;
}

/**
 * Denbora segundotatik mm:ss formatura eta alderantziz bihurtzeko laguntza-klasea.
 */
public static class Denbora
{
    /**
     * Segundo kopurua mm:ss testu bihurtzen du.
     */
    public static string Formatu(int segundoak) => $"{segundoak / 60:00}:{segundoak % 60:00}";

    /**
     * mm:ss formatuko testua segundo bihurtzen du.
     * Formatua zuzena bada true itzultzen du, bestela false.
     */
    public static bool Aztertu(string? testua, out int segundoak)
    {
        segundoak = 0;
        var zatiak = (testua ?? "").Split(':');
        if (zatiak.Length != 2) return false;
        if (!int.TryParse(zatiak[0], out int m) || !int.TryParse(zatiak[1], out int s)) return false;
        if (m < 0 || s < 0 || s > 59) return false;
        segundoak = m * 60 + s;
        return segundoak > 0;
    }
}

/**
 * Itxura-laguntzailea: koloreak, inizialak eta izarrak.
 */
public static class Itxura
{
    static readonly Color[] Koloreak =
    {
        Color.FromArgb("#5B3FD1"), Color.FromArgb("#D6457A"), Color.FromArgb("#E07B2F"),
        Color.FromArgb("#2F9E6B"), Color.FromArgb("#2A7FD1"), Color.FromArgb("#9B3FC9"),
        Color.FromArgb("#C2410C"), Color.FromArgb("#0F766E")
    };

    /**
     * Testu batetik beti kolore bera lortzen du (karaktereen batura erabiliz).
     */
    public static Color Kolorea(string testua)
    {
        int batura = 0;
        foreach (char c in testua) batura += c;
        return Koloreak[batura % Koloreak.Length];
    }

    /**
     * Testuaren lehen letra maiuskulaz itzultzen du.
     */
    public static string Inizala(string testua) =>
        testua.Length > 0 ? testua[..1].ToUpper() : "?";

    /**
     * 0-10 puntuazioa 0-5 izar bihurtzen du.
     */
    public static string Izarrak(double puntuazioa)
    {
        int n = Math.Clamp((int)Math.Round(puntuazioa / 2), 0, 5);
        return new string('★', n) + new string('☆', 5 - n);
    }
}
