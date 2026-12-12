using Makerlab.Domain.Apparaten;

namespace Makerlab.Application.Apparaten;

/// <summary>
// Razor communicates with this file
// Needs apparaat Repository to access the database
/// </summary>
public class ApparaatService
{
    private readonly IApparaatRepository _repository;

    public ApparaatService(IApparaatRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Apparaat>> AlleAsync() => _repository.AlleAsync();

    public Task<Apparaat?> HaalOpAsync(int id) => _repository.HaalOpAsync(id);

    public async Task<Apparaat> ToevoegenAsync(MetaApparaatSubTypes type, string naam, string locatie)
    {
        Apparaat apparaat = type switch
        {
            MetaApparaatSubTypes.Snijder        => new Snijder(naam, locatie),
            MetaApparaatSubTypes.Printer        => new Printer(naam, locatie),
            MetaApparaatSubTypes.Soldeerstation => new Soldeerstation(naam, locatie),
            MetaApparaatSubTypes.VRSet          => new VRSet(naam, locatie),
            _ => throw new ArgumentException("Onbekend apparaattype.")
        };

        await _repository.VoegToeAsync(apparaat);
        return apparaat;
    }

    /// <returns>false if the device no longer exists.</returns>
    public async Task<bool> AanpassenAsync(int id, string naam, string locatie)
    {
        var apparaat = await _repository.HaalOpAsync(id);
        if (apparaat is null) return false;

        apparaat.EditApparaat(naam, locatie);   // domain rule: throws ArgumentException on empty input
        await _repository.BijwerkenAsync(apparaat);
        return true;
    }

    /// <returns>false if the device no longer exists.</returns>
    public Task<bool> VerwijderAsync(int id) => _repository.VerwijderAsync(id);
}
