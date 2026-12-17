using Makerlab.Domain.Apparaten;
namespace Makerlab.Domain.Reservering;

public class Reservering
{
    public int id { get; private set; }
    public int userId { get; private set; }
    public Apparaat apparaat { get; private set; }
    public DateTime beginTijd { get; private set; }
    public DateTime eindTijd { get; private set; }


    private Reservering() { }  

    public Reservering(int userId, Apparaat apparaat, DateTime beginTijd, DateTime eindTijd)
    {
        this.userId = userId;
        this.apparaat = apparaat;
        this.beginTijd = beginTijd;
        this.eindTijd = eindTijd;
    }
}