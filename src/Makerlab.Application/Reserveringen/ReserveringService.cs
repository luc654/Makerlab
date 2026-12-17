using Makerlab.Domain.Apparaten;

namespace Makerlab.Application.Reserveringen;
using Makerlab.Domain.Reservering;

public class ReserveringService
{
    private List<Reservering> _reserveringens = new();

    private bool isConflict(Reservering attemptedReservering)
    {
        // TODO implement this stuff
        bool hasgap = attemptedReservering.apparaat is VRSet;
        
        List<Reservering> sameId = _reserveringens.Where(a => a.apparaat.Id == attemptedReservering.apparaat.Id).ToList();

        // luv linq expression
        List<Reservering> conflictingEntries =
            sameId.Where(a => DateTime.Compare(attemptedReservering.beginTijd, a.eindTijd) < 0 && DateTime.Compare(a.beginTijd, attemptedReservering.eindTijd) < 0).ToList();
        if (conflictingEntries.Count > 0) return true;

        return false;

    }
    
    
    
    // string cause we need to inform the user what happened
    public string makeReservation(int userId, Apparaat apparaat, DateTime beginTijd, DateTime eindTijd)
    {
        Reservering attemptedReservation = new Reservering(userId, apparaat, beginTijd, eindTijd);
        int reservationId = attemptedReservation.id;
        
        // upon editing this, also edit test functions
        string positiveReturnValue = $"Reservation made. ID:{reservationId}"; 
        string overlapReturnValue = $"Reservation failed due to overlapping";


        if (isConflict(attemptedReservation)) return overlapReturnValue;


        _reserveringens.Add(attemptedReservation);
        return positiveReturnValue;
    }
}