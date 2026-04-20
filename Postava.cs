class Postava
{
    public string Jmeno { get; set; }
    public int HP { get; set; }
    public int MaxHP { get; set; }
    public int Utok { get; set; }
    public int Obrana { get; set; }
    public int Level { get; private set; } = 1;
    public int XP { get; private set; } = 0;
    public int Gold { get; set; } = 0;

    public bool JeNazive => HP > 0;

    public Postava(string jmeno)
    {
        Jmeno = jmeno;
        MaxHP = 120;
        HP = 120;
        Utok = 15;
        Obrana = 5;
    }

    public void ZiskejXP(int xp)
    {
        XP += xp;
        while (XP >= XPProNasledujiciLevel())
        {
            Level++;
            MaxHP += 10;
            Utok += 2;
            Obrana += 1;
            HP = MaxHP;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n  LEVEL UP! Jsi ted level {Level}!");
            Console.ResetColor();
        }
    }

    public int XPProNasledujiciLevel()
    {
        return (int)(100 * Math.Pow(Level, 1.5));
    }

    public void VezmiPoskozeni(int mnozstvi)
    {
        HP = Math.Max(0, HP - mnozstvi);
    }

    public void VypisStaty()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n=== {Jmeno} (Valecnik) | Level {Level} ===");
        Console.ResetColor();
        Console.WriteLine($"HP:     {HP}/{MaxHP}");
        Console.WriteLine($"Utok:   {Utok}");
        Console.WriteLine($"Obrana: {Obrana}");
        Console.WriteLine($"Gold:   {Gold}");
        Console.WriteLine($"XP:     {XP}/{XPProNasledujiciLevel()}");
    }
}
