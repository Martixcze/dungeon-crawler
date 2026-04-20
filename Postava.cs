class Postava
{
    public string Jmeno { get; set; }
    public int HP { get; set; }
    public int MaxHP { get; set; }
    public int Utok { get; set; }
    public int Obrana { get; set; }
    public int Level { get; set; } = 1;
    public int XP { get; set; } = 0;
    public int Gold { get; set; } = 0;

    public bool JeNazive()
    {
        return HP > 0;
    }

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
        // tuto cast jsem vytvoril s pomoci AI
        if (XP >= XPProNasledujiciLevel())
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
        // tuto cast jsem vytvoril s pomoci AI
    }

    public int XPProNasledujiciLevel()
    {
        return Level * 100;
    }

    public void VezmiPoskozeni(int mnozstvi)
    {
        HP = HP - mnozstvi;
        if (HP < 0)
            HP = 0;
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
