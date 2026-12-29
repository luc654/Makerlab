using System.Runtime.InteropServices.JavaScript;
using Makerlab.Domain.Apparaten;
using Makerlab.Domain.Kosten;
using Microsoft.VisualBasic;

namespace Makerlab.Application.Reserveringen;
using Makerlab.Domain.Reservering;

public class ReserveringService
{
    // private List<Reservering> _reserveringens = new();

    
    private readonly IReserveringRepository _repository;

    public ReserveringService(IReserveringRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Reservering>> AlleAsync() => _repository.AlleAsync();
    
    public Task<Reservering?> HaalOpAsync(int id) => _repository.HaalOpAsync(id);

    public Task<bool> VerwijderAsync(int id) => _repository.VerwijderAsync(id);

    

    
    private async Task<bool> IsConflictAsync(Reservering attemptedReservering)
    {
        TimeSpan intervalTime = attemptedReservering.apparaat.IntervalTime;
        
        
        var alle = await AlleAsync();

        List<Reservering> sameId = alle.Where(a => a.apparaat.Id == attemptedReservering.apparaat.Id).ToList();

        // luv linq expression
        List<Reservering> conflictingEntries =
            sameId.Where(a => DateTime.Compare(attemptedReservering.beginTijd, a.eindTijd + intervalTime) < 0 && DateTime.Compare(a.beginTijd, attemptedReservering.eindTijd + intervalTime) < 0 && attemptedReservering.id != a.id).ToList();
        if (conflictingEntries.Count > 0) return true;

        return false;
    }
    
    
    
    // string cause we need to inform the user what happened
    public async Task<bool> MakeReservationAsync(int userId, Apparaat apparaat, DateTime beginTijd, DateTime eindTijd)
    {
        
        // check status of apparaat
        if (!checkStatusOfApparaat(apparaat)) throw new ReserveringGeweigerdException($"Reservering gefaald omdat apparaat status '{apparaat.Status}' heeft");
        if(!validateInputTime(beginTijd, eindTijd))throw new ReserveringGeweigerdException($"Eindtijd moet na begintijd zijn");
        if(!validateMaxSessionTime(beginTijd, eindTijd, apparaat.MaxSessieDuur))throw new ReserveringGeweigerdException($"Een sessie op dit apparaat mag maximaal {apparaat.MaxSessieDuur.TotalHours} uur duren.");
        Reservering attemptedReservation = new Reservering(userId, apparaat, beginTijd, eindTijd);
        int reservationId = attemptedReservation.id;
        
        // upon editing this, also edit test functions


        if (await IsConflictAsync(attemptedReservation)) throw new ReserveringGeweigerdException("Reservering niet gemaakt omdat het overlapt met andere reserveringen!");

        await _repository.VoegToeAsync(attemptedReservation);
        return true;
    }
    
    public async Task<bool> AanpassenAsync(int id, Apparaat apparaat, DateTime beginTijd, DateTime eindtijd)
    {
        var reservering = await _repository.HaalOpAsync(id);
        if (reservering is null) return false;

        if (!checkStatusOfApparaat(apparaat)) throw new ReserveringGeweigerdException($"Reservering gefaald omdat apparaat status '{apparaat.Status}' heeft");
        if(!validateInputTime(beginTijd, eindtijd))throw new ReserveringGeweigerdException($"Eindtijd moet na begintijd zijn");
        if(!validateMaxSessionTime(beginTijd, eindtijd, apparaat.MaxSessieDuur))throw new ReserveringGeweigerdException($"Een sessie op dit apparaat mag maximaal {apparaat.MaxSessieDuur.TotalHours} uur duren.");
        
        reservering.EditReservering(apparaat, beginTijd, eindtijd);

        if (await IsConflictAsync(reservering))
            throw new ReserveringGeweigerdException("Dit tijdvak overlapt met een andere reservering op dit apparaat.");

        await _repository.BijwerkenAsync(reservering);
        return true;
    }

    private bool checkStatusOfApparaat(Apparaat selectedApparaat)
    {
        if (selectedApparaat.Status == ApparaatStatus.Beschikbaar) return true;
        return false;
    }

    private bool validateInputTime(DateTime begintijd, DateTime eindtijd)    {
        if (begintijd >= eindtijd ) return false;
        return true;
    }

    private bool validateMaxSessionTime(DateTime begintijd, DateTime eindtijd, TimeSpan MaxSessieDuur)
    {
        if (eindtijd - begintijd > MaxSessieDuur) return false;
        return true;
    }



    public async Task<Decimal> RegistreerGebruikAsync(int reserveringId,  DateTime beginTijd, DateTime eindtijd, int gram)
    {
        if (beginTijd != DateTime.MinValue && eindtijd != DateTime.MinValue)
        {
        KostenBerekenaar kostenBerekenaar = new KostenBerekenaar();
        Reservering reservering = await HaalOpAsync(reserveringId);
        Apparaat apparaat = reservering.apparaat;

        
        if (!isReservationDone(beginTijd)) throw new ReserveringGeweigerdException($"Reservering is nog niet begonnon");

        decimal price = kostenBerekenaar.Bereken(apparaat, berekenDuur(beginTijd, eindtijd), gram, null);
        reservering.RegistreerGebruik(beginTijd, eindtijd, gram, price);
        await _repository.BijwerkenAsync(reservering);
        return price;
        }
        
        
        throw new ReserveringBetalingFoutException("Reservering nog niet gedaan");
        
    }

    private bool isReservationDone(DateTime beginTijd)
    {
        return DateTime.Now >= beginTijd;
    }

    private TimeSpan berekenDuur(DateTime werkelijkBeginTijd, DateTime werkelijkEindTijd)
    {
        return werkelijkEindTijd - werkelijkBeginTijd;
    }
}