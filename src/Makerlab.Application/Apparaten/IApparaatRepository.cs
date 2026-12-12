using Makerlab.Domain.Apparaten;

namespace Makerlab.Application.Apparaten;

/// <summary>
/// Describes WHAT the application needs from storage, without saying HOW.
/// The implementation lives in Infrastructure.
/// </summary>
public interface IApparaatRepository
{
    Task<List<Apparaat>> AlleAsync();
    Task<Apparaat?> HaalOpAsync(int id);
    Task VoegToeAsync(Apparaat apparaat);
    Task BijwerkenAsync(Apparaat apparaat);
    Task<bool> VerwijderAsync(int id);
}
