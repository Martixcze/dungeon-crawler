enum TypMistnosti
{
    Prazdna,
    Nepritel
}

class Mistnost
{
    public TypMistnosti Typ { get; set; }
    public string Nazev { get; set; }
    public string Popis { get; set; }
    public bool JeVyresena { get; set; } = false;
    public Nepritel Nepritel { get; set; } = null;

    public Mistnost(TypMistnosti typ, string nazev, string popis)
    {
        Typ = typ;
        Nazev = nazev;
        Popis = popis;
    }
}
