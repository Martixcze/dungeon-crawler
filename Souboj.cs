enum VysledekSouboje { Vyhral, Prohral, Utekel }

class Souboj
{
    private static Random rng = new Random();

    public static VysledekSouboje SpustSouboj(Postava hrac, Nepritel nepritel)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"SOUBOJ: {hrac.Jmeno} vs {nepritel.Jmeno}");
        Console.ResetColor();
        Console.WriteLine();

        int kolo = 1;
        bool utekel = false;

        while (hrac.JeNazive() && nepritel.JeNazive() && !utekel)
        {
            Console.WriteLine($"Kolo {kolo}");
            VypisHUD(hrac, nepritel);

            Console.WriteLine("Co udělas?");
            Console.WriteLine("  1. Utok");
            Console.WriteLine("  2. Utect (40% sance)");
            Console.Write("\nVyber: ");

            string volba = Console.ReadLine();
            Console.WriteLine();

            if (volba == "1")
            {
                int zakladniDmg = hrac.Utok - nepritel.Obrana;
                int poskozeni = zakladniDmg + rng.Next(-2, 3);
                if (poskozeni < 1)
                    poskozeni = 1;
                nepritel.VezmiPoskozeni(poskozeni);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Utocis na {nepritel.Jmeno} za {poskozeni} poskozeni! ({hrac.Utok} utok - {nepritel.Obrana} obrana)");
                Console.ResetColor();
            }
            else if (volba == "2")
            {
                int sance = rng.Next(100);
                if (sance < 40)
                {
                    utekel = true;
                }
                else
                {
                    Console.WriteLine("Nepodarilo se ti utect!");
                }
            }
            else
            {
                Console.WriteLine("Neplatna volba.");
            }

            if (!nepritel.JeNazive() || utekel)
                break;

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            string zprava = nepritel.Utocit(hrac);
            Console.WriteLine(zprava);
            Console.ResetColor();

            Console.WriteLine();
            Console.Write("Stiskni Enter...");
            Console.ReadLine();
            Console.Clear();
            kolo++;
        }

        if (utekel)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Podarilo se ti utect!");
            Console.ResetColor();
            Console.ReadLine();
            return VysledekSouboje.Utekel;
        }

        if (hrac.JeNazive())
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nPorazil jsi {nepritel.Jmeno}!");
            Console.ResetColor();

            int xp = nepritel.XpOdmena;
            int gold = rng.Next(nepritel.GoldOdmenaMin, nepritel.GoldOdmenaMax + 1);

            hrac.ZiskejXP(xp);
            hrac.Gold = hrac.Gold + gold;

            Console.WriteLine($"Ziskal jsi {xp} XP a {gold} gold.");
            Console.WriteLine($"XP: {hrac.XP}/{hrac.XPProNasledujiciLevel()} | Level: {hrac.Level} | Gold: {hrac.Gold}");

            Console.Write("\nStiskni Enter...");
            Console.ReadLine();
            return VysledekSouboje.Vyhral;
        }
        else
        {
            return VysledekSouboje.Prohral;
        }
    }

    private static void VypisHUD(Postava hrac, Nepritel nepritel)
    {
        // tuto cast jsem vytvoril s pomoci AI
        int tvujEfektivniUtok = hrac.Utok - nepritel.Obrana;
        if (tvujEfektivniUtok < 1)
            tvujEfektivniUtok = 1;
        int nepritelEfektivniUtok = nepritel.Utok - hrac.Obrana;
        if (nepritelEfektivniUtok < 1)
            nepritelEfektivniUtok = 1;
        

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"[{hrac.Jmeno} | HP: {hrac.HP}/{hrac.MaxHP} | Utok: {hrac.Utok} | Obrana: {hrac.Obrana} | Efektivni utok: ~{tvujEfektivniUtok}]");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[{nepritel.VypisStav()} | Utok: {nepritel.Utok} | Obrana: {nepritel.Obrana} | Efektivni utok: ~{nepritelEfektivniUtok}]");
        Console.ResetColor();
        Console.WriteLine();
        // tuto cast jsem vytvoril s pomoci AI
    }
}
