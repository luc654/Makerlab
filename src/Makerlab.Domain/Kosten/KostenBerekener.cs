using Makerlab.Domain.Apparaten;
using Makerlab.Domain.Gebruiker;

namespace Makerlab.Domain.Kosten;

public class KostenBerekenaar
{
    public decimal Bereken(Apparaat apparaat, TimeSpan duur, int gram, Gebruiker.Gebruiker gebruiker)
    {
        // ITariefSoort tarief = TariefVoor(gebruiker.rol);
        // decimal basis = apparaat.BerekenBasiskosten(duur, gram);
        // return Math.Round(tarief.BerekenBedrag(basis), 2, MidpointRounding.AwayFromZero);
        
        return Math.Round(TariefVoor(gebruiker.rol).BerekenBedrag(apparaat.BerekenBasiskosten(duur, gram)), 2, MidpointRounding.AwayFromZero);
    }

    // Aanname, labbeheerder telt als medewerker
    private static ITariefSoort TariefVoor(GebruikerEnums rol) => rol switch
    {
        GebruikerEnums.Student      => new StudentTarief(),
        GebruikerEnums.Medewerker   => new MedewerkerTarief(),
        GebruikerEnums.Labbeheerder => new MedewerkerTarief(),
        GebruikerEnums.Extern       => new ExternTarief(),
        _ => throw new ArgumentException("Onbekende rol.")
    };
}



