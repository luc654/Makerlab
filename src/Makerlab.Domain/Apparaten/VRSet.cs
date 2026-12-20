namespace Makerlab.Domain.Apparaten;

public class VRSet : Apparaat
{
    
    private VRSet() {}
    public VRSet(string naam, string locatie) : base (naam, locatie) {}
    public override TimeSpan MaxSessieDuur => new TimeSpan(0, 1, 0, 0, 0);

    public decimal calculateCost()
    {
        throw new NotImplementedException();
    }
}