using Microsoft.Maui.Graphics;
using SQLite;

namespace MusikaKudeaketa.Modeloak;

/// <summary>
/// Musikari baten datuak (taula: Musikaria).
/// IzenOsoa, Azpitestua, Inizialak eta Kolorea kalkulatuak dira, ez dira datu-basean gordetzen.
/// </summary>
public class Musikaria
{
    /// <summary>
    /// Identifikatzailea (gako nagusia, automatikoki sortzen da).
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    /// <summary>
    /// Izena.
    /// </summary>
    public string Izena { get; set; } = "";
    /// <summary>
    /// Abizenak.
    /// </summary>
    public string Abizenak { get; set; } = "";
    /// <summary>
    /// Jaiotza-data.
    /// </summary>
    public DateTime JaiotzeData { get; set; }
    /// <summary>
    /// Nazionalitatea.
    /// </summary>
    public string Nazionalitatea { get; set; } = "";
    /// <summary>
    /// Musikariaren instrumentu nagusia.
    /// </summary>
    public string Instrumentua { get; set; } = "";
    /// <summary>
    /// Izena eta abizenak elkarrekin (kalkulatua, ez da gordetzen).
    /// </summary>
    public string IzenOsoa => $"{Izena} {Abizenak}";
    /// <summary>
    /// Zerrendan bigarren lerroan erakusteko testua (kalkulatua).
    /// </summary>
    public string Azpitestua => $"{Instrumentua} · {Nazionalitatea}";
    /// <summary>
    /// Izenaren eta abizenaren lehen letrak maiuskulaz (kalkulatua).
    /// </summary>
    public string Inizialak => ((Izena.Length > 0 ? Izena[..1] : "") + (Abizenak.Length > 0 ? Abizenak[..1] : "")).ToUpper();
    /// <summary>
    /// Elementuaren kolorea, izenaren arabera (kalkulatua).
    /// </summary>
    public Color Kolorea => Itxura.Kolorea(IzenOsoa);
}

/// <summary>
/// Musika-talde baten datuak (taula: Taldea).
/// </summary>
public class Taldea
{
    /// <summary>
    /// Identifikatzailea (gako nagusia, automatikoki sortzen da).
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    /// <summary>
    /// Izena.
    /// </summary>
    public string Izena { get; set; } = "";
    /// <summary>
    /// Taldearen jatorrizko herrialdea.
    /// </summary>
    public string Herrialdea { get; set; } = "";
    /// <summary>
    /// Taldea sortu zen urtea.
    /// </summary>
    public int SortzeUrtea { get; set; }
    /// <summary>
    /// Genero musikala.
    /// </summary>
    public string Generoa { get; set; } = "";
    /// <summary>
    /// Zerrendan bigarren lerroan erakusteko testua (kalkulatua).
    /// </summary>
    public string Azpitestua => $"{Herrialdea} · {SortzeUrtea} · {Generoa}";
}

/// <summary>
/// Taldeen eta musikarien arteko N:M erlazioa (taula tartekaria).
/// Erregistro bakoitzak talde bat eta musikari bat lotzen ditu.
/// </summary>
public class TaldeMusikaria
{
    /// <summary>
    /// Identifikatzailea (gako nagusia, automatikoki sortzen da).
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    /// <summary>
    /// Taldearen identifikatzailea (kanpo-gakoa).
    /// </summary>
    public int TaldeaId { get; set; }
    /// <summary>
    /// Musikariaren identifikatzailea (kanpo-gakoa).
    /// </summary>
    public int MusikariaId { get; set; }
}

/// <summary>
/// Disko baten datuak (taula: Diskoa).
/// TaldeaId-k diskoa zein talderi dagokion adierazten du.
/// </summary>
public class Diskoa
{
    /// <summary>
    /// Identifikatzailea (gako nagusia, automatikoki sortzen da).
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    /// <summary>
    /// Izenburua.
    /// </summary>
    public string Izenburua { get; set; } = "";
    /// <summary>
    /// Diskoa argitaratu zen data.
    /// </summary>
    public DateTime ArgitalpenData { get; set; }
    /// <summary>
    /// Taldearen identifikatzailea (kanpo-gakoa).
    /// </summary>
    public int TaldeaId { get; set; }
    /// <summary>
    /// Genero musikala.
    /// </summary>
    public string Generoa { get; set; } = "";
    /// <summary>
    /// Puntuazioa, 0tik 10era.
    /// </summary>
    public double Puntuazioa { get; set; }

    /// <summary>
    /// Diskoaren taldearen izena (ez da gordetzen, zerrendan erakusteko soilik).
    /// </summary>
    [Ignore]
    public string TaldeIzena { get; set; } = "";
    /// <summary>
    /// Zerrendan bigarren lerroan erakusteko testua (kalkulatua).
    /// </summary>
    public string Azpitestua => $"{ArgitalpenData.Year} · {Generoa} · {Puntuazioa:0.0}/10";
    /// <summary>
    /// Izenburuaren lehen letra (kalkulatua).
    /// </summary>
    public string Inizala => Itxura.Inizala(Izenburua);
    /// <summary>
    /// Elementuaren kolorea, izenaren arabera (kalkulatua).
    /// </summary>
    public Color Kolorea => Itxura.Kolorea(Izenburua);
    /// <summary>
    /// Puntuazioa izar bihurtuta (kalkulatua).
    /// </summary>
    public string Izarrak => Itxura.Izarrak(Puntuazioa);
    /// <summary>
    /// Izarrak eta puntuazio zenbakia elkarrekin (kalkulatua).
    /// </summary>
    public string PuntuazioTestua => $"{Itxura.Izarrak(Puntuazioa)}  {Puntuazioa:0.0}";
}

/// <summary>
/// Disko bateko abesti baten datuak (taula: Abestia).
/// Iraupena segundotan gordetzen da.
/// </summary>
public class Abestia
{
    /// <summary>
    /// Identifikatzailea (gako nagusia, automatikoki sortzen da).
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    /// <summary>
    /// Abestia zein diskotakoa den (kanpo-gakoa).
    /// </summary>
    public int DiskoaId { get; set; }
    /// <summary>
    /// Izena.
    /// </summary>
    public string Izena { get; set; } = "";
    /// <summary>
    /// Abestiaren iraupena segundotan.
    /// </summary>
    public int Segundoak { get; set; }
    /// <summary>
    /// Pistaren zenbakia diskoan.
    /// </summary>
    public int PistaZenbakia { get; set; }
    /// <summary>
    /// Iraupena mm:ss formatuan (kalkulatua).
    /// </summary>
    public string Iraupena => Denbora.Formatu(Segundoak);
}

/// <summary>
/// Bilaketaren emaitza bakar bat.
/// Ez da taula bat, zerrendan erakusteko soilik erabiltzen da.
/// </summary>
public class Emaitza
{
    /// <summary>
    /// Emaitza mota: Diskoa, Taldea, Musikaria, Abestia edo Generoa.
    /// </summary>
    public string Mota { get; set; } = "";
    /// <summary>
    /// Izenburua.
    /// </summary>
    public string Izenburua { get; set; } = "";
    /// <summary>
    /// Emaitzaren azalpen laburra.
    /// </summary>
    public string Xehetasuna { get; set; } = "";
    /// <summary>
    /// Emaitza musikari bat bada, musikaria bera.
    /// </summary>
    public Musikaria? Musikaria { get; set; }
    /// <summary>
    /// Emaitzari dagokion diskoa (baldin badago).
    /// </summary>
    public int? DiskoaId { get; set; }
    /// <summary>
    /// Emaitzari dagokion taldea (baldin badago).
    /// </summary>
    public int? TaldeaId { get; set; }
    /// <summary>
    /// Emaitzaren zirkuluan erakusteko letrak.
    /// </summary>
    public string Inizalak { get; set; } = "";
    /// <summary>
    /// Emaitzaren zirkuluaren kolorea.
    /// </summary>
    public Color Kolorea { get; set; } = Colors.Gray;
}

/// <summary>
/// Denbora segundotatik mm:ss formatura eta alderantziz bihurtzeko laguntza-klasea.
/// </summary>
public static class Denbora
{
    /// <summary>
    /// Segundo kopurua mm:ss testu bihurtzen du.
    /// </summary>
    public static string Formatu(int segundoak) => $"{segundoak / 60:00}:{segundoak % 60:00}";

    /// <summary>
    /// mm:ss formatuko testua segundo bihurtzen du.
    /// Formatua zuzena bada true itzultzen du, bestela false.
    /// </summary>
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

/// <summary>
/// Itxura-laguntzailea: koloreak, inizialak eta izarrak.
/// </summary>
public static class Itxura
{
    static readonly Color[] Koloreak =
    {
        Color.FromArgb("#5B3FD1"), Color.FromArgb("#D6457A"), Color.FromArgb("#E07B2F"),
        Color.FromArgb("#2F9E6B"), Color.FromArgb("#2A7FD1"), Color.FromArgb("#9B3FC9"),
        Color.FromArgb("#C2410C"), Color.FromArgb("#0F766E")
    };

    /// <summary>
    /// Testu batetik beti kolore bera lortzen du (karaktereen batura erabiliz).
    /// </summary>
    public static Color Kolorea(string testua)
    {
        int batura = 0;
        foreach (char c in testua) batura += c;
        return Koloreak[batura % Koloreak.Length];
    }

    /// <summary>
    /// Testuaren lehen letra maiuskulaz itzultzen du.
    /// </summary>
    public static string Inizala(string testua) =>
        testua.Length > 0 ? testua[..1].ToUpper() : "?";

    /// <summary>
    /// 0-10 puntuazioa 0-5 izar bihurtzen du.
    /// </summary>
    public static string Izarrak(double puntuazioa)
    {
        int n = Math.Clamp((int)Math.Round(puntuazioa / 2), 0, 5);
        return new string('★', n) + new string('☆', 5 - n);
    }
}
