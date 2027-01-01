namespace Makerlab.Domain.Apparaten;

public class Printer : Apparaat
{
    
    private Printer() {}
    
    public Printer(string naam, string locatie) : base(naam, locatie) {}
    private Filamenttype filament;
    public override bool CertificateRequired => false;
    public override TimeSpan MaxSessieDuur => new TimeSpan(0, 12, 0, 0, 0);
    
    public override decimal BerekenBasiskosten(TimeSpan totalTime, int grams)
    {
        // round hours upwards because fuck the students
        decimal startedHours = (decimal)Math.Ceiling(totalTime.TotalHours);
        return (grams * 0.05m) + (startedHours * 0.50m);
    }

    public enum Filamenttype
    {
        PLA,
        PETG
    }

}
