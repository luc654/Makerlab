using Makerlab.Domain.Apparaten;
namespace Makerlab.Domain.Reservering;

public class Reservering
{
    public int id { get; private set; }
    public int userId { get; private set; }
    public Apparaat apparaat { get; private set; }
    public DateTime beginTijd { get; private set; }
    public DateTime eindTijd { get; private set; }

    public DateTime? werkelijkBegin { get; private set; }
    public DateTime? werkelijkEind { get; private set; }
    
    public int? gramFilament { get; private set; }
    public decimal? kosten { get; private set; }
    public bool IsGeregistreerd => werkelijkEind.HasValue;

    
    private Reservering() { }  

    public Reservering(int userId, Apparaat apparaat, DateTime beginTijd, DateTime eindTijd)
    {
        if (beginTijd > eindTijd)
            throw new ArgumentException("Begintijd mag niet later dan Eindtijd zijn", nameof(apparaat));
        
        this.userId = userId;
        this.apparaat = apparaat;
        this.beginTijd = beginTijd;
        this.eindTijd = eindTijd;
    }
    
    public void EditReservering(Apparaat apparaat, DateTime beginTijd, DateTime eindtijd)
    {
        if (apparaat is null)
            throw new ArgumentException("Naam mag niet leeg zijn.", nameof(apparaat));
        if (beginTijd == DateTime.MinValue)
            throw new ArgumentException("Begintijd mag niet leeg zijn.", nameof(beginTijd));
        if (eindtijd == DateTime.MinValue)
            throw new ArgumentException("Eindtijd mag niet leeg zijn.", nameof(eindtijd));
        if (beginTijd >= eindtijd)
            throw new ArgumentException("Begintijd mag niet later dan Eindtijd zijn", nameof(apparaat));

        
        
        this.apparaat = apparaat;
        this.beginTijd = beginTijd;
        this.eindTijd = eindtijd;
    }

    public void RegistreerGebruik(DateTime beginTijd, DateTime eindTijd, int gram, decimal cost)
    {
        werkelijkBegin = beginTijd;
        werkelijkEind = eindTijd;
        gramFilament = gram;
        this.kosten = cost;

    }
    
}