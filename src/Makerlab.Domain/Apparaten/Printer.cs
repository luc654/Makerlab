namespace Makerlab.Domain.Apparaten;

public class Printer : Apparaat
{
    
    private Printer() {}
    
    public Printer(string naam, string locatie) : base(naam, locatie) {}
    private Filamenttype filament;
    public override bool CertificateRequired => false;
    public override TimeSpan MaxSessieDuur => new TimeSpan(0, 12, 0, 0, 0);

    // Takes the amount of grams, returns a price. For simplisity sake round grams upwards
    // 
    public override decimal BerekenBasiskosten(TimeSpan totalTime, int grams)
    {
        throw new NotImplementedException();
    }
    public enum Filamenttype
    {
        PLA,
        PETG
    }

}
