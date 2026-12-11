using SQLite;

namespace MusikaKudeaketa.Modeloak;

/// <summary>
/// SQLite datu-baserako sarbide-geruza.
/// Pantailek ez dute inoiz datu-basea zuzenean ukitzen, klase honetako metodoak erabiltzen dituzte.
/// </summary>
public static class Datuak
{
    /// <summary>
    /// SQLite datu-baseko konexioa, aplikazio osoan partekatua.
    /// </summary>
    static readonly SQLiteConnection db;

    /// <summary>
    /// Datu-basea irekitzen du, taulak sortzen ditu eta hutsik badago hasierako datuak sartzen ditu.
    /// </summary>
    static Datuak()
    {
        string bidea = Path.Combine(FileSystem.AppDataDirectory, "musika.db3");
        db = new SQLiteConnection(bidea);
        db.CreateTable<Musikaria>();
        db.CreateTable<Taldea>();
        db.CreateTable<TaldeMusikaria>();
        db.CreateTable<Diskoa>();
        db.CreateTable<Abestia>();

        if (db.Table<Taldea>().Count() == 0)
            HasierakoDatuak();
    }

    /// <summary>
    /// Lehen aldiz exekutatzean sartzen diren adibide-datuak.
    /// </summary>
    static void HasierakoDatuak()
    {
        var jon = new Musikaria { Izena = "Jon", Abizenak = "Etxeberria", JaiotzeData = new DateTime(1980, 3, 12), Nazionalitatea = "Euskal Herria", Instrumentua = "Gitarra" };
        var ane = new Musikaria { Izena = "Ane", Abizenak = "Goikoetxea", JaiotzeData = new DateTime(1985, 7, 2), Nazionalitatea = "Euskal Herria", Instrumentua = "Ahotsa" };
        var mikel = new Musikaria { Izena = "Mikel", Abizenak = "Arregi", JaiotzeData = new DateTime(1978, 11, 23), Nazionalitatea = "Espainia", Instrumentua = "Bateria" };
        var sara = new Musikaria { Izena = "Sara", Abizenak = "Lopez", JaiotzeData = new DateTime(1990, 1, 30), Nazionalitatea = "Frantzia", Instrumentua = "Baxua" };
        var leire = new Musikaria { Izena = "Leire", Abizenak = "Urrutia", JaiotzeData = new DateTime(1995, 5, 9), Nazionalitatea = "Euskal Herria", Instrumentua = "Teklatua" };
        var pello = new Musikaria { Izena = "Pello", Abizenak = "Mendizabal", JaiotzeData = new DateTime(1988, 9, 17), Nazionalitatea = "Euskal Herria", Instrumentua = "Biolina" };
        db.InsertAll(new[] { jon, ane, mikel, sara, leire, pello });

        var haize = new Taldea { Izena = "Haize Beltza", Herrialdea = "Euskal Herria", SortzeUrtea = 2005, Generoa = "Rocka" };
        var lur = new Taldea { Izena = "Lur eta Itsaso", Herrialdea = "Espainia", SortzeUrtea = 1998, Generoa = "Folka" };
        var neon = new Taldea { Izena = "Neon Hegoak", Herrialdea = "Frantzia", SortzeUrtea = 2015, Generoa = "Pop elektronikoa" };
        db.InsertAll(new[] { haize, lur, neon });

        Lotu(haize, jon); Lotu(haize, ane); Lotu(haize, mikel);
        Lotu(lur, jon); Lotu(lur, sara); Lotu(lur, pello);
        Lotu(neon, leire); Lotu(neon, sara); Lotu(neon, ane);

        var d1 = new Diskoa { Izenburua = "Gau luzea", ArgitalpenData = new DateTime(2012, 5, 20), TaldeaId = haize.Id, Generoa = "Rocka", Puntuazioa = 8.5 };
        var d2 = new Diskoa { Izenburua = "Itsasoa", ArgitalpenData = new DateTime(2003, 9, 1), TaldeaId = lur.Id, Generoa = "Folka", Puntuazioa = 7 };
        var d3 = new Diskoa { Izenburua = "Argi berria", ArgitalpenData = new DateTime(2019, 3, 8), TaldeaId = neon.Id, Generoa = "Pop elektronikoa", Puntuazioa = 9 };
        var d4 = new Diskoa { Izenburua = "Mendiko haizea", ArgitalpenData = new DateTime(2016, 11, 4), TaldeaId = haize.Id, Generoa = "Rock gogorra", Puntuazioa = 7.5 };
        db.InsertAll(new[] { d1, d2, d3, d4 });

        A(d1, "Hasiera", 215, 1); A(d1, "Euria", 262, 2); A(d1, "Amaiera", 198, 3);
        A(d2, "Olatuak", 240, 1); A(d2, "Portua", 187, 2);
        A(d3, "Neon", 201, 1); A(d3, "Gauaren erdian", 233, 2); A(d3, "Hegan", 256, 3); A(d3, "Argia", 190, 4);
        A(d4, "Tximista", 178, 1); A(d4, "Haizea", 244, 2);
    }

    /// <summary>
    /// Abesti bat sortu eta diskoari gehitzen dio (hasierako datuetarako).
    /// </summary>
    static void A(Diskoa d, string izena, int segundoak, int pista) =>
        db.Insert(new Abestia { DiskoaId = d.Id, Izena = izena, Segundoak = segundoak, PistaZenbakia = pista });

    /// <summary>
    /// Musikari bat talde batekin lotzen du (N:M erlazioa).
    /// </summary>
    static void Lotu(Taldea t, Musikaria m) =>
        db.Insert(new TaldeMusikaria { TaldeaId = t.Id, MusikariaId = m.Id });

    /// <summary>
    /// Taldearen izena itzultzen du bere Id-aren bidez.
    /// </summary>
    static string TaldeIzena(int id) => db.Find<Taldea>(id)?.Izena ?? "";

    // Diskoak
    /// <summary>
    /// Disko guztiak itzultzen ditu, taldearen izenarekin.
    /// </summary>
    public static List<Diskoa> Diskoak()
    {
        var zerrenda = db.Table<Diskoa>().ToList();
        foreach (var d in zerrenda) d.TaldeIzena = TaldeIzena(d.TaldeaId);
        return zerrenda;
    }

    /// <summary>
    /// Talde jakin baten diskoak itzultzen ditu.
    /// </summary>
    public static List<Diskoa> TaldearenDiskoak(Taldea t) => Diskoak().Where(d => d.TaldeaId == t.Id).ToList();

    /// <summary>
    /// Disko berria datu-basean sartzen du.
    /// </summary>
    public static void DiskoaGehitu(Diskoa d) => db.Insert(d);
    /// <summary>
    /// Dagoen diskoaren datuak eguneratzen ditu.
    /// </summary>
    public static void DiskoaEguneratu(Diskoa d) => db.Update(d);

    /// <summary>
    /// Diskoa eta bere abesti guztiak ezabatzen ditu.
    /// </summary>
    public static void DiskoaEzabatu(Diskoa d)
    {
        db.Execute("DELETE FROM Abestia WHERE DiskoaId = ?", d.Id);
        db.Delete(d);
    }

    // Abestiak
    /// <summary>
    /// Disko baten abestiak itzultzen ditu, pista zenbakiaren arabera ordenatuta.
    /// </summary>
    public static List<Abestia> Abestiak(Diskoa d)
    {
        int id = d.Id;
        return db.Table<Abestia>().Where(a => a.DiskoaId == id).OrderBy(a => a.PistaZenbakia).ToList();
    }

    /// <summary>
    /// Diskoaren iraupena kalkulatzen du, abestien iraupenak batuz.
    /// </summary>
    public static string Iraupena(Diskoa d) => Denbora.Formatu(Abestiak(d).Sum(a => a.Segundoak));

    /// <summary>
    /// Abesti berria sartzen du.
    /// </summary>
    public static void AbestiaGehitu(Abestia a) => db.Insert(a);
    /// <summary>
    /// Abestiaren datuak eguneratzen ditu.
    /// </summary>
    public static void AbestiaEguneratu(Abestia a) => db.Update(a);
    /// <summary>
    /// Abestia ezabatzen du.
    /// </summary>
    public static void AbestiaEzabatu(Abestia a) => db.Delete(a);

    /// <summary>
    /// Pista zenbaki hori diskoko beste abesti batek erabiltzen duen egiaztatzen du.
    /// abestiaId-rekin editatzen ari den abestia baztertzen da.
    /// </summary>
    public static bool PistaErabilita(int diskoaId, int pista, int abestiaId) =>
        db.Table<Abestia>().Where(a => a.DiskoaId == diskoaId && a.PistaZenbakia == pista && a.Id != abestiaId).Count() > 0;

    // Taldeak
    /// <summary>
    /// Talde guztiak itzultzen ditu.
    /// </summary>
    public static List<Taldea> Taldeak() => db.Table<Taldea>().ToList();
    /// <summary>
    /// Talde berria sartzen du.
    /// </summary>
    public static void TaldeaGehitu(Taldea t) => db.Insert(t);
    /// <summary>
    /// Taldearen datuak eguneratzen ditu.
    /// </summary>
    public static void TaldeaEguneratu(Taldea t) => db.Update(t);

    /// <summary>
    /// Taldea ezabatzen du.
    /// Diskoak baditu ez du ezabatzen eta false itzultzen du.
    /// </summary>
    public static bool TaldeaEzabatu(Taldea t)
    {
        int id = t.Id;
        if (db.Table<Diskoa>().Where(d => d.TaldeaId == id).Count() > 0) return false;
        db.Execute("DELETE FROM TaldeMusikaria WHERE TaldeaId = ?", t.Id);
        db.Delete(t);
        return true;
    }

    // Musikariak
    /// <summary>
    /// Musikari guztiak itzultzen ditu.
    /// </summary>
    public static List<Musikaria> Musikariak() => db.Table<Musikaria>().ToList();
    /// <summary>
    /// Musikari bat itzultzen du bere Id-aren bidez (ez badago, null).
    /// </summary>
    public static Musikaria? MusikariaLortu(int id) => db.Find<Musikaria>(id);
    /// <summary>
    /// Musikari berria sartzen du.
    /// </summary>
    public static void MusikariaGehitu(Musikaria m) => db.Insert(m);
    /// <summary>
    /// Musikariaren datuak eguneratzen ditu.
    /// </summary>
    public static void MusikariaEguneratu(Musikaria m) => db.Update(m);

    /// <summary>
    /// Musikaria eta taldeekin dituen loturak ezabatzen ditu.
    /// </summary>
    public static void MusikariaEzabatu(Musikaria m)
    {
        db.Execute("DELETE FROM TaldeMusikaria WHERE MusikariaId = ?", m.Id);
        db.Delete(m);
    }

    // N:M erlazioa
    /// <summary>
    /// Talde bateko musikariak itzultzen ditu (JOIN bidez).
    /// </summary>
    public static List<Musikaria> Kideak(Taldea t) =>
        db.Query<Musikaria>(
            "SELECT m.* FROM Musikaria m JOIN TaldeMusikaria tm ON tm.MusikariaId = m.Id WHERE tm.TaldeaId = ?", t.Id);

    /// <summary>
    /// Musikari batek parte hartu duen taldeak itzultzen ditu (JOIN bidez).
    /// </summary>
    public static List<Taldea> MusikariarenTaldeak(Musikaria m) =>
        db.Query<Taldea>(
            "SELECT t.* FROM Taldea t JOIN TaldeMusikaria tm ON tm.TaldeaId = t.Id WHERE tm.MusikariaId = ?", m.Id);

    /// <summary>
    /// Talde horretan oraindik ez dauden musikariak itzultzen ditu.
    /// </summary>
    public static List<Musikaria> EzKideak(Taldea t)
    {
        var kideak = Kideak(t);
        return Musikariak().Where(m => !kideak.Any(k => k.Id == m.Id)).ToList();
    }

    /// <summary>
    /// Musikaria taldean sartzen du, lehendik ez badago.
    /// </summary>
    public static void KideaGehitu(Taldea t, Musikaria m)
    {
        var dago = db.Query<TaldeMusikaria>(
            "SELECT * FROM TaldeMusikaria WHERE TaldeaId = ? AND MusikariaId = ?", t.Id, m.Id);
        if (dago.Count == 0) Lotu(t, m);
    }

    /// <summary>
    /// Musikaria taldetik kentzen du (musikaria ez da ezabatzen).
    /// </summary>
    public static void KideaKendu(Taldea t, Musikaria m) =>
        db.Execute("DELETE FROM TaldeMusikaria WHERE TaldeaId = ? AND MusikariaId = ?", t.Id, m.Id);

    // Estatistikak
    /// <summary>
    /// Hasiera pantailako estatistikak kalkulatzen ditu.
    /// </summary>
    public static (int Diskoak, int Taldeak, int Musikariak, int Abestiak, double Batezbestekoa, string Onena, string Luzeena) Estatistikak()
    {
        var diskoak = Diskoak();
        double batezbestekoa = diskoak.Count > 0 ? diskoak.Average(d => d.Puntuazioa) : 0;
        var onena = diskoak.OrderByDescending(d => d.Puntuazioa).FirstOrDefault();
        var luzeena = diskoak.OrderByDescending(d => Abestiak(d).Sum(a => a.Segundoak)).FirstOrDefault();

        return (
            diskoak.Count,
            db.Table<Taldea>().Count(),
            db.Table<Musikaria>().Count(),
            db.Table<Abestia>().Count(),
            batezbestekoa,
            onena != null ? $"{onena.Izenburua} (★ {onena.Puntuazioa:0.0})" : "-",
            luzeena != null ? $"{luzeena.Izenburua} ({Iraupena(luzeena)})" : "-");
    }

    // mota: 0 diskoa, 1 taldea, 2 musikaria, 3 abestia, 4 generoa, 5 denak
    /// <summary>
    /// Testua bilatzen du aukeratutako motaren arabera.
    /// mota: 0 diskoa, 1 taldea, 2 musikaria, 3 abestia, 4 generoa, 5 denak.
    /// </summary>
    public static List<Emaitza> Bilatu(int mota, string testua)
    {
        testua = testua.Trim();
        var emaitzak = new List<Emaitza>();
        var diskoak = Diskoak();
        // Testua bilatutako hitza duen ala ez (maiuskulak/minuskulak kontuan hartu gabe)
        bool Bat(string s) => s.Contains(testua, StringComparison.OrdinalIgnoreCase);

        if (mota == 0 || mota == 5)
            foreach (var d in diskoak.Where(d => Bat(d.Izenburua)))
                emaitzak.Add(new Emaitza { Mota = "Diskoa", Izenburua = d.Izenburua, Xehetasuna = $"{d.TaldeIzena} · {d.ArgitalpenData.Year}", DiskoaId = d.Id, Inizalak = d.Inizala, Kolorea = d.Kolorea });

        if (mota == 1 || mota == 5)
            foreach (var t in Taldeak().Where(t => Bat(t.Izena)))
                emaitzak.Add(new Emaitza { Mota = "Taldea", Izenburua = t.Izena, Xehetasuna = t.Azpitestua, TaldeaId = t.Id, Inizalak = Itxura.Inizala(t.Izena), Kolorea = Itxura.Kolorea(t.Izena) });

        if (mota == 2 || mota == 5)
            foreach (var m in Musikariak().Where(m => Bat(m.IzenOsoa)))
                emaitzak.Add(new Emaitza { Mota = "Musikaria", Izenburua = m.IzenOsoa, Xehetasuna = m.Azpitestua, Musikaria = m, Inizalak = m.Inizialak, Kolorea = m.Kolorea });

        if (mota == 3 || mota == 5)
            foreach (var d in diskoak)
                foreach (var a in Abestiak(d).Where(a => Bat(a.Izena)))
                    emaitzak.Add(new Emaitza { Mota = "Abestia", Izenburua = a.Izena, Xehetasuna = $"{d.Izenburua} · {d.TaldeIzena} · {a.Iraupena}", DiskoaId = d.Id, Inizalak = "♪", Kolorea = d.Kolorea });

        if (mota == 4 || mota == 5)
        {
            foreach (var d in diskoak.Where(d => Bat(d.Generoa)))
                emaitzak.Add(new Emaitza { Mota = "Generoa", Izenburua = d.Generoa, Xehetasuna = $"Diskoa: {d.Izenburua}", DiskoaId = d.Id, Inizalak = "#", Kolorea = Itxura.Kolorea(d.Generoa) });
            foreach (var t in Taldeak().Where(t => Bat(t.Generoa)))
                emaitzak.Add(new Emaitza { Mota = "Generoa", Izenburua = t.Generoa, Xehetasuna = $"Taldea: {t.Izena}", TaldeaId = t.Id, Inizalak = "#", Kolorea = Itxura.Kolorea(t.Generoa) });
        }

        return emaitzak;
    }
}
