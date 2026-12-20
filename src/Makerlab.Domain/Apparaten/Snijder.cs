namespace Makerlab.Domain.Apparaten;

public class Snijder : Apparaat
{
    private Snijder() {}
    
    public Snijder(string naam, string locatie) : base (naam, locatie) {}
    public override TimeSpan MaxSessieDuur => new TimeSpan(0, 2, 0, 0, 0);

    public decimal calculateCost(TimeSpan totalTime)
    {
        throw new NotImplementedException();
    }
}