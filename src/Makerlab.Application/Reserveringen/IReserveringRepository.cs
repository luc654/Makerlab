using Makerlab.Domain.Reservering;

namespace Makerlab.Application.Reserveringen;

public interface IReserveringRepository
{
    Task<List<Reservering>> AlleAsync();
    Task<Reservering?> HaalOpAsync(int id);
    Task VoegToeAsync(Reservering reservering);
    Task BijwerkenAsync(Reservering reservering);
    Task<bool> VerwijderAsync(int id);
}