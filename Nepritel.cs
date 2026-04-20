abstract class Nepritel
{
    public string Jmeno { get; set; }
    public int HP { get; set; }
    public int MaxHP { get; set; }
    public int Utok { get; set; }
    public int Obrana { get; set; }
    public int XpOdmena { get; set; }
    public int GoldOdmenaMin { get; set; }
    public int GoldOdmenaMax { get; set; }

    public bool JeNazive()
    {
        return HP > 0;
    }

    public abstract string Utocit(Postava hrac);

    public void VezmiPoskozeni(int mnozstvi)
    {
        HP = HP - mnozstvi;
        if (HP < 0)
            HP = 0;
    }

    public string VypisStav()
    {
        return $"{Jmeno} | HP: {HP}/{MaxHP}";
    }
}
