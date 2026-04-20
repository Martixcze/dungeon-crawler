class Program
{
    static Postava hrac = null;
    static Dungeon dungeon = null;

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Dungeon Crawler";
        HlavniMenu();
    }

    static void HlavniMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║         DUNGEON CRAWLER          ║");
            Console.WriteLine("╚══════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("1. Nova hra");
            Console.WriteLine("2. Pravidla");
            Console.WriteLine("3. Konec");
            Console.Write("\nVyber: ");

            string volba = Console.ReadLine();
            switch (volba)
            {
                case "1": NovaHra(); break;
                case "2": UkazPravidla(); break;
                case "3": return;
                default:
                    Console.WriteLine("Neplatna volba.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void NovaHra()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════╗");
        Console.WriteLine("║        VYBER POSTAVY             ║");
        Console.WriteLine("╚══════════════════════════════════╝");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("1. Valecnik");
        Console.ResetColor();
        Console.WriteLine("   HP: 120 | Utok: 15 | Obrana: 12");
        Console.WriteLine();
        Console.Write("Vyber postavu (1): ");
        Console.ReadLine();

        Console.Write("\nZadej jmeno hrdiny: ");
        string jmeno = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(jmeno)) jmeno = "Hrdina";

        hrac = new Postava(jmeno);
        dungeon = new Dungeon(10);

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Vitej, {hrac.Jmeno}! Vstupujes do dungeonu...");
        Console.ResetColor();
        Console.Write("Stiskni Enter...");
        Console.ReadLine();

        HerniCyklus();
    }

    static void HerniCyklus()
    {
        while (hrac.JeNazive)
        {
            Console.Clear();
            var mistnost = dungeon.GetAktualniMistnost();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Mistnost {dungeon.AktualniMistnost + 1}/{dungeon.CelkovyPocet}: {mistnost.Nazev}");
            Console.ResetColor();
            Console.WriteLine(mistnost.Popis);
            Console.WriteLine();

            if (!mistnost.JeVyresena)
            {
                if (mistnost.Typ == TypMistnosti.Nepritel)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Pozor! {mistnost.Nepritel.Jmeno} te napada!");
                    Console.ResetColor();
                    Console.Write("Stiskni Enter...");
                    Console.ReadLine();

                    var vysledek = Souboj.SpustSouboj(hrac, mistnost.Nepritel);
                    if (vysledek == VysledekSouboje.Prohral)
                        hrac.HP = 0;
                    else
                        mistnost.JeVyresena = true;
                }
                else
                {
                    Console.WriteLine("Nic tu neni. Pokracujes dal.");
                    mistnost.JeVyresena = true;
                }
            }

            if (!hrac.JeNazive) break;

            if (!dungeon.MaDalsiMistnost())
            {
                VyhernaObrazovka();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Co chces delat?");
            Console.WriteLine("1. Dal");
            Console.WriteLine("2. Zobrazit statistiky");
            Console.Write("\nVyber: ");

            string volba = Console.ReadLine();
            if (volba == "2")
            {
                Console.Clear();
                hrac.VypisStaty();
                Console.Write("\nStiskni Enter...");
                Console.ReadLine();
            }
            else
            {
                dungeon.PostupDale();
            }
        }

        if (!hrac.JeNazive)
            GameOver();
    }

    static void UkazPravidla()
    {
        Console.Clear();
        Console.WriteLine("PRAVIDLA\n");
        Console.WriteLine("Prochazis dungeon s 10 mistnostmi.");
        Console.WriteLine("V mistnostech muzes narazit na goblina.");
        Console.WriteLine();
        Console.WriteLine("SOUBOJ:");
        Console.WriteLine("  1 - Utok");
        Console.WriteLine("  2 - Utect (40% sance)");
        Console.WriteLine();
        Console.Write("Stiskni Enter...");
        Console.ReadLine();
    }

    static void GameOver()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("╔══════════════════════════════════╗");
        Console.WriteLine("║            GAME OVER             ║");
        Console.WriteLine("╚══════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine($"\n{hrac.Jmeno} padl v dungenu.");
        Console.WriteLine($"Mistnost: {dungeon.AktualniMistnost + 1}/{dungeon.CelkovyPocet}");
        Console.WriteLine($"Level: {hrac.Level} | Gold: {hrac.Gold}");
        Console.Write("\nStiskni Enter...");
        Console.ReadLine();
    }

    static void VyhernaObrazovka()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("╔══════════════════════════════════╗");
        Console.WriteLine("║           VITEZSTVI!             ║");
        Console.WriteLine("╚══════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine($"\n{hrac.Jmeno} zdolal dungeon!");
        Console.WriteLine($"Level: {hrac.Level} | Gold: {hrac.Gold}");
        Console.Write("\nStiskni Enter...");
        Console.ReadLine();
    }
}
