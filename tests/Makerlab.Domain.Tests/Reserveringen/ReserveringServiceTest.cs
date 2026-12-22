using Makerlab.Application.Reserveringen;
using Makerlab.Domain.Apparaten;

namespace Makerlab.Domain.Tests.ReserveringenTest;

using Makerlab.Domain.Reservering;

public class NepReserveringRepository : IReserveringRepository
{
    private readonly List<Reservering> _data = new();
    private int _volgendeId = 1;

    public IReadOnlyList<Reservering> Data => _data;

    public Task<List<Reservering>> AlleAsync() => Task.FromResult(_data.Select(Kopie).ToList());

    public Task<Reservering?> HaalOpAsync(int id) =>
        Task.FromResult(_data.Where(r => r.id == id).Select(Kopie).FirstOrDefault());

    public Task VoegToeAsync(Reservering reservering)
    {
        typeof(Reservering).GetProperty("id")!.SetValue(reservering, _volgendeId++);
        _data.Add(Kopie(reservering));
        return Task.CompletedTask;
    }

    public Task BijwerkenAsync(Reservering reservering)
    {
        var index = _data.FindIndex(r => r.id == reservering.id);
        if (index >= 0) _data[index] = Kopie(reservering);
        return Task.CompletedTask;
    }

    public Task<bool> VerwijderAsync(int id) => Task.FromResult(_data.RemoveAll(r => r.id == id) > 0);

    private static Reservering Kopie(Reservering bron)
    {
        var kopie = (Reservering)Activator.CreateInstance(typeof(Reservering), nonPublic: true)!;
        foreach (var naam in new[] { "id", "userId", "apparaat", "beginTijd", "eindTijd" })
        {
            var eigenschap = typeof(Reservering).GetProperty(naam)!;
            eigenschap.SetValue(kopie, eigenschap.GetValue(bron));
        }
        return kopie;
    }
}

public class ReserveringServiceTest
{
    private const int UserId = 1;

    private static DateTime Om(int uur, int minuut = 0, int dag = 10) => new(2027, 1, dag, uur, minuut, 0);

    private static Apparaat NieuwApparaat(MetaApparaatSubTypes type, int id = 1)
    {
        Apparaat apparaat = type switch
        {
            MetaApparaatSubTypes.Snijder => new Snijder($"Lasersnijder {id}", "Werkplaats A"),
            MetaApparaatSubTypes.Printer => new Printer($"3D-printer {id}", "Werkplaats A"),
            MetaApparaatSubTypes.Soldeerstation => new Soldeerstation($"Soldeerstation {id}", "Werkplaats A"),
            MetaApparaatSubTypes.VRSet => new VRSet($"VR-set {id}", "Werkplaats A"),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
        typeof(Apparaat).GetProperty("Id")!.SetValue(apparaat, id);
        return apparaat;
    }

    private static async Task AssertGeweigerd(Func<Task> actie)
    {
        var ex = await Assert.ThrowsAsync<ReserveringGeweigerdException>(actie);
        Assert.False(string.IsNullOrWhiteSpace(ex.Message));
    }

    private static async Task<(ReserveringService service, NepReserveringRepository repo)> ServiceMetBestaandeReservering(
        Apparaat apparaat, DateTime begin, DateTime eind)
    {
        var repo = new NepReserveringRepository();
        var service = new ReserveringService(repo);
        Assert.True(await service.MakeReservationAsync(UserId, apparaat, begin, eind));
        return (service, repo);
    }

    [Fact]
    public async Task EersteReservering_WordtGeaccepteerd()
    {
        var repo = new NepReserveringRepository();
        var service = new ReserveringService(repo);

        Assert.True(await service.MakeReservationAsync(UserId, NieuwApparaat(MetaApparaatSubTypes.Snijder), Om(10), Om(12)));

        Assert.Single(repo.Data);
    }

    [Theory]
    [InlineData(8, 0, 9, 0)]
    [InlineData(13, 0, 14, 0)]
    [InlineData(12, 0, 13, 0)]
    [InlineData(9, 0, 10, 0)]
    public async Task R1_GeenOverlap_WordtGeaccepteerd(int beginUur, int beginMin, int eindUur, int eindMin)
    {
        var snijder = NieuwApparaat(MetaApparaatSubTypes.Snijder);
        var (service, repo) = await ServiceMetBestaandeReservering(snijder, Om(10), Om(12));

        Assert.True(await service.MakeReservationAsync(UserId, snijder, Om(beginUur, beginMin), Om(eindUur, eindMin)));

        Assert.Equal(2, repo.Data.Count);
    }

    [Theory]
    [InlineData(11, 0, 13, 0)]
    [InlineData(9, 0, 11, 0)]
    [InlineData(10, 30, 11, 30)]
    [InlineData(10, 0, 12, 0)]
    [InlineData(11, 59, 13, 0)]
    [InlineData(9, 0, 10, 1)]
    public async Task R1_Overlap_WordtGeweigerd(int beginUur, int beginMin, int eindUur, int eindMin)
    {
        var snijder = NieuwApparaat(MetaApparaatSubTypes.Snijder);
        var (service, repo) = await ServiceMetBestaandeReservering(snijder, Om(10), Om(12));

        await AssertGeweigerd(() => service.MakeReservationAsync(UserId, snijder, Om(beginUur, beginMin), Om(eindUur, eindMin)));

        Assert.Single(repo.Data);
    }

    [Fact]
    public async Task R1_VolledigOmBestaandeHeen_WordtGeweigerd()
    {
        var printer = NieuwApparaat(MetaApparaatSubTypes.Printer);
        var (service, repo) = await ServiceMetBestaandeReservering(printer, Om(10), Om(12));

        await AssertGeweigerd(() => service.MakeReservationAsync(UserId, printer, Om(9), Om(13)));

        Assert.Single(repo.Data);
    }

    [Fact]
    public async Task R1_ZelfdeTijdvakAnderApparaat_WordtGeaccepteerd()
    {
        var snijder1 = NieuwApparaat(MetaApparaatSubTypes.Snijder, id: 1);
        var snijder2 = NieuwApparaat(MetaApparaatSubTypes.Snijder, id: 2);
        var (service, repo) = await ServiceMetBestaandeReservering(snijder1, Om(10), Om(12));

        Assert.True(await service.MakeReservationAsync(UserId, snijder2, Om(10), Om(12)));

        Assert.Equal(2, repo.Data.Count);
    }

    [Theory]
    [InlineData(MetaApparaatSubTypes.Snijder, 120)]
    [InlineData(MetaApparaatSubTypes.Printer, 720)]
    [InlineData(MetaApparaatSubTypes.Soldeerstation, 240)]
    [InlineData(MetaApparaatSubTypes.VRSet, 60)]
    public async Task R2_PreciesMaximaleDuur_WordtGeaccepteerd(MetaApparaatSubTypes type, int minuten)
    {
        var repo = new NepReserveringRepository();
        var service = new ReserveringService(repo);

        Assert.True(await service.MakeReservationAsync(UserId, NieuwApparaat(type), Om(8), Om(8).AddMinutes(minuten)));

        Assert.Single(repo.Data);
    }

    [Theory]
    [InlineData(MetaApparaatSubTypes.Snijder, 121)]
    [InlineData(MetaApparaatSubTypes.Printer, 721)]
    [InlineData(MetaApparaatSubTypes.Soldeerstation, 241)]
    [InlineData(MetaApparaatSubTypes.VRSet, 61)]
    public async Task R2_EenMinuutTeLang_WordtGeweigerd(MetaApparaatSubTypes type, int minuten)
    {
        var repo = new NepReserveringRepository();
        var service = new ReserveringService(repo);

        await AssertGeweigerd(() => service.MakeReservationAsync(UserId, NieuwApparaat(type), Om(8), Om(8).AddMinutes(minuten)));

        Assert.Empty(repo.Data);
    }

    [Fact]
    public async Task R2_SessieOverMiddernacht_WordtGeaccepteerd()
    {
        var repo = new NepReserveringRepository();
        var service = new ReserveringService(repo);

        Assert.True(await service.MakeReservationAsync(UserId, NieuwApparaat(MetaApparaatSubTypes.Printer), Om(22, dag: 10), Om(2, dag: 11)));

        Assert.Single(repo.Data);
    }

    [Fact]
    public async Task R2_SessieVanMeerDanEenDag_WordtGeweigerd()
    {
        var repo = new NepReserveringRepository();
        var service = new ReserveringService(repo);

        await AssertGeweigerd(() => service.MakeReservationAsync(UserId, NieuwApparaat(MetaApparaatSubTypes.Snijder), Om(10, dag: 10), Om(10, 30, dag: 11)));

        Assert.Empty(repo.Data);
    }

    [Fact]
    public async Task EindtijdGelijkAanBegintijd_WordtGeweigerd()
    {
        var repo = new NepReserveringRepository();
        var service = new ReserveringService(repo);

        await AssertGeweigerd(() => service.MakeReservationAsync(UserId, NieuwApparaat(MetaApparaatSubTypes.Snijder), Om(10), Om(10)));

        Assert.Empty(repo.Data);
    }

    [Fact]
    public async Task EindtijdVoorBegintijd_WordtGeweigerd()
    {
        var repo = new NepReserveringRepository();
        var service = new ReserveringService(repo);

        await AssertGeweigerd(() => service.MakeReservationAsync(UserId, NieuwApparaat(MetaApparaatSubTypes.Snijder), Om(12), Om(10)));

        Assert.Empty(repo.Data);
    }

    [Theory]
    [InlineData(ApparaatStatus.Onderhoud)]
    [InlineData(ApparaatStatus.Defect)]
    public async Task R3_ApparaatNietBeschikbaar_WordtGeweigerd(ApparaatStatus status)
    {
        var repo = new NepReserveringRepository();
        var service = new ReserveringService(repo);
        var snijder = NieuwApparaat(MetaApparaatSubTypes.Snijder);
        snijder.changeStatus(status);

        await AssertGeweigerd(() => service.MakeReservationAsync(UserId, snijder, Om(10), Om(11)));

        Assert.Empty(repo.Data);
    }

    [Theory]
    [InlineData(11, 15, 11, 45)]
    [InlineData(9, 0, 9, 45)]
    public async Task R5_VrSetMetVijftienMinutenErtussen_WordtGeaccepteerd(int beginUur, int beginMin, int eindUur, int eindMin)
    {
        var vrSet = NieuwApparaat(MetaApparaatSubTypes.VRSet);
        var (service, repo) = await ServiceMetBestaandeReservering(vrSet, Om(10), Om(11));

        Assert.True(await service.MakeReservationAsync(UserId, vrSet, Om(beginUur, beginMin), Om(eindUur, eindMin)));

        Assert.Equal(2, repo.Data.Count);
    }

    [Theory]
    [InlineData(11, 14, 11, 45)]
    [InlineData(9, 0, 9, 46)]
    [InlineData(11, 0, 11, 30)]
    public async Task R5_VrSetMetMinderDanVijftienMinutenErtussen_WordtGeweigerd(int beginUur, int beginMin, int eindUur, int eindMin)
    {
        var vrSet = NieuwApparaat(MetaApparaatSubTypes.VRSet);
        var (service, repo) = await ServiceMetBestaandeReservering(vrSet, Om(10), Om(11));

        await AssertGeweigerd(() => service.MakeReservationAsync(UserId, vrSet, Om(beginUur, beginMin), Om(eindUur, eindMin)));

        Assert.Single(repo.Data);
    }

    [Fact]
    public async Task Aanpassen_OverlapAlleenMetZichzelf_WordtGeaccepteerd()
    {
        var snijder = NieuwApparaat(MetaApparaatSubTypes.Snijder);
        var (service, repo) = await ServiceMetBestaandeReservering(snijder, Om(10), Om(12));
        var id = repo.Data.Single().id;

        var gelukt = await service.AanpassenAsync(id, snijder, Om(10, 30), Om(12));

        Assert.True(gelukt);
        Assert.Equal(Om(10, 30), repo.Data.Single().beginTijd);
        Assert.Equal(Om(12), repo.Data.Single().eindTijd);
    }

    [Fact]
    public async Task Aanpassen_NaarOverlapMetAndereReservering_WordtGeweigerd()
    {
        var snijder = NieuwApparaat(MetaApparaatSubTypes.Snijder);
        var (service, repo) = await ServiceMetBestaandeReservering(snijder, Om(10), Om(12));
        Assert.True(await service.MakeReservationAsync(UserId, snijder, Om(13), Om(14)));
        var tweede = repo.Data.Single(r => r.beginTijd == Om(13));

        await AssertGeweigerd(() => service.AanpassenAsync(tweede.id, snijder, Om(11), Om(13)));

        var opgeslagen = repo.Data.Single(r => r.id == tweede.id);
        Assert.Equal(Om(13), opgeslagen.beginTijd);
        Assert.Equal(Om(14), opgeslagen.eindTijd);
    }

    [Fact]
    public async Task Aanpassen_EindtijdVoorBegintijd_WordtGeweigerd()
    {
        var snijder = NieuwApparaat(MetaApparaatSubTypes.Snijder);
        var (service, repo) = await ServiceMetBestaandeReservering(snijder, Om(10), Om(12));
        var id = repo.Data.Single().id;

        await AssertGeweigerd(() => service.AanpassenAsync(id, snijder, Om(12), Om(11)));

        Assert.Equal(Om(10), repo.Data.Single().beginTijd);
        Assert.Equal(Om(12), repo.Data.Single().eindTijd);
    }

    [Fact]
    public async Task Aanpassen_LangerDanMaximaleDuur_WordtGeweigerd()
    {
        var snijder = NieuwApparaat(MetaApparaatSubTypes.Snijder);
        var (service, repo) = await ServiceMetBestaandeReservering(snijder, Om(10), Om(12));
        var id = repo.Data.Single().id;

        await AssertGeweigerd(() => service.AanpassenAsync(id, snijder, Om(10), Om(12, 1)));

        Assert.Equal(Om(12), repo.Data.Single().eindTijd);
    }

    [Fact]
    public async Task Aanpassen_OnbekendeReservering_GeeftFalse()
    {
        var repo = new NepReserveringRepository();
        var service = new ReserveringService(repo);

        var gelukt = await service.AanpassenAsync(999, NieuwApparaat(MetaApparaatSubTypes.Snijder), Om(10), Om(11));

        Assert.False(gelukt);
    }
}
