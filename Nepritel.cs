abstract class Nepritel
{
    public string Jmeno { get; protected set; }
    public int HP { get; set; }
    public int MaxHP { get; protected set; }
    public int Utok { get; protected set; }
    public int Obrana { get; protected set; }
    public int XpOdmena { get; protected set; }
    public int GoldOdmenaMin { get; protected set; }
    public int GoldOdmenaMax { get; protected set; }

    public bool JeNazive => HP > 0;

    public abstract string Utocit(Postava hrac);

    public void VezmiPoskozeni(int mnozstvi)
    {
        HP = Math.Max(0, HP - mnozstvi);
    }

    public string VypisStav()
    {
        return $"{Jmeno} | HP: {HP}/{MaxHP}";
    }
}
