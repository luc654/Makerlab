namespace Makerlab.Domain.Reservering;

public class ReserveringGeweigerdException : Exception
{
    public ReserveringGeweigerdException(string message) : base(message)
    {
        // pass message directly to base exception
    }

}