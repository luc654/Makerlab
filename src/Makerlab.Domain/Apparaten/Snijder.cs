namespace Makerlab.Domain.Apparaten;

public class Snijder : Apparaat
{
    private Snijder() {}
    
    public Snijder(string naam, string locatie) : base (naam, locatie) {}
    public override TimeSpan MaxSessieDuur => new TimeSpan(0, 2, 0, 0, 0);

    public override decimal BerekenBasiskosten(TimeSpan totalTime, int grams)
    {
        // erhm why are you doing it * 1.00m :nerd
        return (decimal)Math.Ceiling(totalTime.TotalMinutes / 10.0) * 1.00m;
    }


}