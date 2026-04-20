class Dungeon
{
    private static Random rng = new Random();

    public List<Mistnost> Mistnosti { get; private set; }
    public int AktualniMistnost { get; private set; } = 0;
    public int CelkovyPocet => Mistnosti.Count;

    private static string[] nazvy = {
        "Temna chodba", "Kamenna komnata", "Strazni sin",
        "Stara kobka", "Opustena mistnost", "Kostnice"
    };

    private static string[] popisyPrazdne = {
        "Mistnost je prazdna, jen prach a ticho.",
        "Nic zajimaveho, jen stare kosti a pavuciny.",
        "Ticho. Jen tvoje kroky odrazeji od zdi."
    };

    public Dungeon(int pocetMistnosti = 10)
    {
        Mistnosti = GenerujMistnosti(pocetMistnosti);
    }

    private List<Mistnost> GenerujMistnosti(int pocet)
    {
        var mistnosti = new List<Mistnost>();

        mistnosti.Add(new Mistnost(TypMistnosti.Prazdna, "Vstupni hala",
            "Vchazis do temneho podzemi. Vzduch je studeny a vlhky."));

        for (int i = 1; i < pocet; i++)
        {
            string nazev = nazvy[rng.Next(nazvy.Length)];
            int nahodne = rng.Next(100);

            if (nahodne < 60)
            {
                var m = new Mistnost(TypMistnosti.Nepritel, nazev, "Z tmy se vynoruje Goblin!");
                m.Nepritel = new Goblin();
                mistnosti.Add(m);
            }
            else
            {
                string popis = popisyPrazdne[rng.Next(popisyPrazdne.Length)];
                mistnosti.Add(new Mistnost(TypMistnosti.Prazdna, nazev, popis));
            }
        }

        return mistnosti;
    }

    public Mistnost GetAktualniMistnost()
    {
        return Mistnosti[AktualniMistnost];
    }

    public bool MaDalsiMistnost()
    {
        return AktualniMistnost < Mistnosti.Count - 1;
    }

    public void PostupDale()
    {
        AktualniMistnost++;
    }
}
