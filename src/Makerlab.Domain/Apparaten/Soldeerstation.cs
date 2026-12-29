namespace Makerlab.Domain.Apparaten;

public class Soldeerstation : Apparaat
{   
    private Soldeerstation() {}
    public Soldeerstation(string naam, string locatie) : base (naam, locatie) {}
    public override TimeSpan MaxSessieDuur => new TimeSpan(0, 4, 0, 0, 0);
    public override decimal BerekenBasiskosten(TimeSpan totalTime, int grams)
    {
        throw new NotImplementedException();
    }


}