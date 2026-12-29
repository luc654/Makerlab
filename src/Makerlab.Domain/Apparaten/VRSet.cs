namespace Makerlab.Domain.Apparaten;

public class VRSet : Apparaat
{
    
    private VRSet() {}
    public VRSet(string naam, string locatie) : base (naam, locatie) {}
    public override TimeSpan MaxSessieDuur => new TimeSpan(0, 1, 0, 0, 0);

    public override TimeSpan IntervalTime => new TimeSpan(0, 0, 15, 0, 0);

    public override decimal BerekenBasiskosten(TimeSpan totalTime, int grams)
    {
        throw new NotImplementedException();
    }
}