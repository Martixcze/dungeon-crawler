class Goblin : Nepritel
{
    private static Random rng = new Random();

    public Goblin()
    {
        Jmeno = "Goblin";
        MaxHP = 30;
        HP = 30;
        Utok = 12;
        Obrana = 3;
        XpOdmena = 20;
        GoldOdmenaMin = 5;
        GoldOdmenaMax = 10;
    }

    public override string Utocit(Postava hrac)
    {
        int poskozeni = Utok - hrac.Obrana + rng.Next(-1, 2); // tento radek jsem vytvoril s pomoci AI
        if (poskozeni < 1)
            poskozeni = 1;
        hrac.VezmiPoskozeni(poskozeni);
        return $"Goblin te uderi za {poskozeni} poskozeni! ({Utok} utok - {hrac.Obrana} obrana)";
    }
}
