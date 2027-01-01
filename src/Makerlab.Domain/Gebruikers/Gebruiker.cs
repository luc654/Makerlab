namespace Makerlab.Domain.Gebruiker;

public class Gebruiker
{
    public int id { get; private set; }
    public string Naam { get; private set; }
    public GebruikerEnums rol { get; private set; }
    public GebruikerBevoegdheidsStatus gebruikerBevoegdheidsStatus { get; private set; }
    
    private Gebruiker() { }

    public Gebruiker(string naam, GebruikerEnums rol, GebruikerBevoegdheidsStatus shi)
    {
        this.gebruikerBevoegdheidsStatus = shi;
        this.rol = rol;
        this.Naam = naam;
    }
}