using Makerlab.Domain.Apparaten;
using Makerlab.Domain.Kosten;

namespace Makerlab.Domain.Tests.KostenTest;

using Makerlab.Domain.Gebruiker;

public class KostenBerekenaarTest
{
    private static Apparaat NieuwApparaat(MetaApparaatSubTypes type) => type switch
    {
        MetaApparaatSubTypes.Snijder => new Snijder("Lasersnijder 1", "Werkplaats A"),
        MetaApparaatSubTypes.Printer => new Printer("3D-printer 1", "Werkplaats A"),
        MetaApparaatSubTypes.Soldeerstation => new Soldeerstation("Soldeerstation 1", "Werkplaats A"),
        MetaApparaatSubTypes.VRSet => new VRSet("VR-set 1", "Werkplaats A"),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

    [Theory]
    [InlineData(0, 0.00)]
    [InlineData(1, 1.00)]
    [InlineData(10, 1.00)]
    [InlineData(11, 2.00)]
    [InlineData(20, 2.00)]
    [InlineData(21, 3.00)]
    public void R7_Lasersnijder_PerBegonnenTienMinuten(int minuten, double verwacht)
    {
        var snijder = NieuwApparaat(MetaApparaatSubTypes.Snijder);

        var basis = snijder.BerekenBasiskosten(TimeSpan.FromMinutes(minuten), 0);

        Assert.Equal((decimal)verwacht, basis);
    }

    [Theory]
    [InlineData(0, 0, 0.00)]
    [InlineData(60, 0, 0.50)]
    [InlineData(61, 0, 1.00)]
    [InlineData(61, 25, 2.25)]
    [InlineData(720, 100, 11.00)]
    public void R7_Printer_PerBegonnenUurPlusFilament(int minuten, int gram, double verwacht)
    {
        var printer = NieuwApparaat(MetaApparaatSubTypes.Printer);

        var basis = printer.BerekenBasiskosten(TimeSpan.FromMinutes(minuten), gram);

        Assert.Equal((decimal)verwacht, basis);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(60)]
    public void R7_VrSet_VastBedragPerSessie(int minuten)
    {
        var vrSet = NieuwApparaat(MetaApparaatSubTypes.VRSet);

        var basis = vrSet.BerekenBasiskosten(TimeSpan.FromMinutes(minuten), 0);

        Assert.Equal(2.00m, basis);
    }

    [Fact]
    public void R7_Soldeerstation_IsGratis()
    {
        var soldeerstation = NieuwApparaat(MetaApparaatSubTypes.Soldeerstation);

        var basis = soldeerstation.BerekenBasiskosten(TimeSpan.FromMinutes(240), 0);

        Assert.Equal(0.00m, basis);
    }

    [Theory]
    [InlineData(GebruikerEnums.Student, 2.25)]
    [InlineData(GebruikerEnums.Medewerker, 1.13)]
    [InlineData(GebruikerEnums.Labbeheerder, 1.13)]
    [InlineData(GebruikerEnums.Extern, 3.38)]
    public void R8_R9_PrinterTariefPerRolMetAfronding(GebruikerEnums rol, double verwacht)
    {
        var berekenaar = new KostenBerekenaar();

        var prijs = berekenaar.Bereken(NieuwApparaat(MetaApparaatSubTypes.Printer), TimeSpan.FromMinutes(61), 25, rol);

        Assert.Equal((decimal)verwacht, prijs);
    }

    [Theory]
    [InlineData(GebruikerEnums.Student, 2.00)]
    [InlineData(GebruikerEnums.Medewerker, 1.00)]
    [InlineData(GebruikerEnums.Extern, 3.00)]
    public void R8_LasersnijderTariefPerRol(GebruikerEnums rol, double verwacht)
    {
        var berekenaar = new KostenBerekenaar();

        var prijs = berekenaar.Bereken(NieuwApparaat(MetaApparaatSubTypes.Snijder), TimeSpan.FromMinutes(11), 0, rol);

        Assert.Equal((decimal)verwacht, prijs);
    }

    [Fact]
    public void R9_HalveCentWordtNaarBovenAfgerond()
    {
        var berekenaar = new KostenBerekenaar();

        var prijs = berekenaar.Bereken(NieuwApparaat(MetaApparaatSubTypes.Printer), TimeSpan.FromMinutes(61), 25, GebruikerEnums.Medewerker);

        Assert.NotEqual(1.12m, prijs);
        Assert.Equal(1.13m, prijs);
    }

    [Fact]
    public void R9_EindbedragHeeftMaximaalTweeDecimalen()
    {
        var berekenaar = new KostenBerekenaar();

        var prijs = berekenaar.Bereken(NieuwApparaat(MetaApparaatSubTypes.Printer), TimeSpan.FromMinutes(61), 25, GebruikerEnums.Extern);

        Assert.Equal(prijs, Math.Round(prijs, 2));
    }
}
