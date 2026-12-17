using Makerlab.Application.Reserveringen;
using Makerlab.Domain.Apparaten;

namespace Makerlab.Domain.Tests.ReserveringenTest;

using Makerlab.Domain.Reservering;

public class NepReserveringRepository : IReserveringRepository
{
    public List<Reservering> Data { get; } = new();

    public Task<List<Reservering>> AlleAsync() => Task.FromResult(Data.ToList());

    public Task<Reservering?> HaalOpAsync(int id) => Task.FromResult(Data.FirstOrDefault(r => r.id == id));

    public Task VoegToeAsync(Reservering reservering)
    {
        Data.Add(reservering);
        return Task.CompletedTask;
    }

    public Task BijwerkenAsync(Reservering reservering) => Task.CompletedTask;

    public Task<bool> VerwijderAsync(int id) => Task.FromResult(Data.RemoveAll(r => r.id == id) > 0);
}

public class ReserveringServiceTest
{
    private const string Geaccepteerd = "Reservation made";
    private const string Geweigerd = "Reservation failed due to overlapping";

    private const int UserId = 1;

    private static DateTime Om(int uur, int minuut = 0) => new(2027, 1, 10, uur, minuut, 0);

    private static async Task<ReserveringService> ServiceMetBestaandeReservering(Apparaat apparaat)
    {
        var service = new ReserveringService(new NepReserveringRepository());
        await service.MakeReservationAsync(UserId, apparaat, Om(10), Om(12));
        return service;
    }

    [Fact]
    public async Task EersteReservering_WordtGeaccepteerd()
    {
        var service = new ReserveringService(new NepReserveringRepository());
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");

        var resultaat = await service.MakeReservationAsync(UserId, snijder, Om(10), Om(12));

        Assert.StartsWith(Geaccepteerd, resultaat);
    }

    [Fact]
    public async Task VolledigErvoor_WordtGeaccepteerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = await ServiceMetBestaandeReservering(snijder);

        var resultaat = await service.MakeReservationAsync(UserId, snijder, Om(8), Om(9));

        Assert.StartsWith(Geaccepteerd, resultaat);
    }

    [Fact]
    public async Task VolledigErna_WordtGeaccepteerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = await ServiceMetBestaandeReservering(snijder);

        var resultaat = await service.MakeReservationAsync(UserId, snijder, Om(13), Om(14));

        Assert.StartsWith(Geaccepteerd, resultaat);
    }

    [Fact]
    public async Task GedeeltelijkeOverlapAanHetEind_WordtGeweigerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = await ServiceMetBestaandeReservering(snijder);

        var resultaat = await service.MakeReservationAsync(UserId, snijder, Om(11), Om(13));

        Assert.Equal(Geweigerd, resultaat);
    }

    [Fact]
    public async Task GedeeltelijkeOverlapAanHetBegin_WordtGeweigerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = await ServiceMetBestaandeReservering(snijder);

        var resultaat = await service.MakeReservationAsync(UserId, snijder, Om(9), Om(11));

        Assert.Equal(Geweigerd, resultaat);
    }

    [Fact]
    public async Task VolledigBinnenBestaande_WordtGeweigerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = await ServiceMetBestaandeReservering(snijder);

        var resultaat = await service.MakeReservationAsync(UserId, snijder, Om(10, 30), Om(11, 30));

        Assert.Equal(Geweigerd, resultaat);
    }

    [Fact]
    public async Task VolledigOmBestaandeHeen_WordtGeweigerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = await ServiceMetBestaandeReservering(snijder);

        var resultaat = await service.MakeReservationAsync(UserId, snijder, Om(9), Om(13));

        Assert.Equal(Geweigerd, resultaat);
    }

    [Fact]
    public async Task ExactHetzelfdeTijdvak_WordtGeweigerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = await ServiceMetBestaandeReservering(snijder);

        var resultaat = await service.MakeReservationAsync(UserId, snijder, Om(10), Om(12));

        Assert.Equal(Geweigerd, resultaat);
    }

    [Fact]
    public async Task AansluitendErna_WordtGeaccepteerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = await ServiceMetBestaandeReservering(snijder);

        var resultaat = await service.MakeReservationAsync(UserId, snijder, Om(12), Om(13));

        Assert.StartsWith(Geaccepteerd, resultaat);
    }

    [Fact]
    public async Task AansluitendErvoor_WordtGeaccepteerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = await ServiceMetBestaandeReservering(snijder);

        var resultaat = await service.MakeReservationAsync(UserId, snijder, Om(9), Om(10));

        Assert.StartsWith(Geaccepteerd, resultaat);
    }

    [Fact]
    public async Task EenMinuutOverlap_WordtGeweigerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = await ServiceMetBestaandeReservering(snijder);

        var resultaat = await service.MakeReservationAsync(UserId, snijder, Om(11, 59), Om(13));

        Assert.Equal(Geweigerd, resultaat);
    }
}
