using Makerlab.Application.Reserveringen;
using Makerlab.Domain.Apparaten;

namespace Makerlab.Domain.Tests.ReserveringenTest;

using Makerlab.Domain.Gebruiker;
using Makerlab.Domain.Reservering;

public class GebruikRegistrerenTest
{
    private const int UserId = 1;

    private static DateTime Verleden(int uur, int minuut = 0) => new(2026, 6, 1, uur, minuut, 0);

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

    private static async Task<(ReserveringService service, NepReserveringRepository repo, int id)> MetReservering(
        MetaApparaatSubTypes type, DateTime begin, DateTime eind)
    {
        var repo = new NepReserveringRepository();
        var service = new ReserveringService(repo);
        await service.MakeReservationAsync(UserId, NieuwApparaat(type), begin, eind);
        return (service, repo, repo.Data.Single().id);
    }

    private static async Task AssertGeweigerd(Func<Task> actie)
    {
        var ex = await Record.ExceptionAsync(actie);
        Assert.NotNull(ex);
        Assert.True(ex is ReserveringGeweigerdException or ReserveringBetalingFoutException or ArgumentException,
            $"Verwacht een weigering, maar kreeg {ex!.GetType().Name}: {ex.Message}");
    }

    [Fact]
    public async Task Registreren_Geldig_SlaatTijdenGramEnKostenOp()
    {
        var (service, repo, id) = await MetReservering(MetaApparaatSubTypes.Printer, Verleden(10), Verleden(12));

        var prijs = await service.RegistreerGebruikAsync(id, Verleden(10), Verleden(11, 1), 25, GebruikerEnums.Student);

        var opgeslagen = repo.Data.Single();
        Assert.Equal(2.25m, prijs);
        Assert.Equal(2.25m, opgeslagen.kosten);
        Assert.Equal(Verleden(10), opgeslagen.werkelijkBegin);
        Assert.Equal(Verleden(11, 1), opgeslagen.werkelijkEind);
        Assert.Equal(25, opgeslagen.gramFilament);
        Assert.True(opgeslagen.IsGeregistreerd);
    }

    [Fact]
    public async Task Registreren_Medewerker_KrijgtAfgerondTarief()
    {
        var (service, repo, id) = await MetReservering(MetaApparaatSubTypes.Printer, Verleden(10), Verleden(12));

        var prijs = await service.RegistreerGebruikAsync(id, Verleden(10), Verleden(11, 1), 25, GebruikerEnums.Medewerker);

        Assert.Equal(1.13m, prijs);
        Assert.Equal(1.13m, repo.Data.Single().kosten);
    }

    [Fact]
    public async Task NogNietGeregistreerd_HeeftGeenKosten()
    {
        var (_, repo, _) = await MetReservering(MetaApparaatSubTypes.Printer, Verleden(10), Verleden(12));

        var reservering = repo.Data.Single();

        Assert.False(reservering.IsGeregistreerd);
        Assert.Null(reservering.kosten);
    }

    [Fact]
    public async Task TweedeKeerRegistreren_WordtGeweigerd()
    {
        var (service, repo, id) = await MetReservering(MetaApparaatSubTypes.Snijder, Verleden(10), Verleden(12));
        await service.RegistreerGebruikAsync(id, Verleden(10), Verleden(10, 11), 0, GebruikerEnums.Student);

        await Assert.ThrowsAsync<ReserveringGeweigerdException>(
            () => service.RegistreerGebruikAsync(id, Verleden(10), Verleden(11), 0, GebruikerEnums.Student));

        Assert.Equal(2.00m, repo.Data.Single().kosten);
    }

    [Fact]
    public async Task GratisSessie_TeltOokAlsGeregistreerd()
    {
        var (service, repo, id) = await MetReservering(MetaApparaatSubTypes.Soldeerstation, Verleden(10), Verleden(12));

        var prijs = await service.RegistreerGebruikAsync(id, Verleden(10), Verleden(12), 0, GebruikerEnums.Student);

        Assert.Equal(0.00m, prijs);
        Assert.True(repo.Data.Single().IsGeregistreerd);
        await Assert.ThrowsAsync<ReserveringGeweigerdException>(
            () => service.RegistreerGebruikAsync(id, Verleden(10), Verleden(12), 0, GebruikerEnums.Student));
    }

    [Fact]
    public async Task OnbekendeReservering_WordtGeweigerd()
    {
        var service = new ReserveringService(new NepReserveringRepository());

        await Assert.ThrowsAsync<ReserveringGeweigerdException>(
            () => service.RegistreerGebruikAsync(999, Verleden(10), Verleden(11), 0, GebruikerEnums.Student));
    }

    [Fact]
    public async Task LegeTijden_WordenGeweigerd()
    {
        var (service, repo, id) = await MetReservering(MetaApparaatSubTypes.Snijder, Verleden(10), Verleden(12));

        await Assert.ThrowsAsync<ReserveringBetalingFoutException>(
            () => service.RegistreerGebruikAsync(id, DateTime.MinValue, DateTime.MinValue, 0, GebruikerEnums.Student));

        Assert.False(repo.Data.Single().IsGeregistreerd);
    }

    [Fact]
    public async Task GebruikInDeToekomst_WordtGeweigerd()
    {
        var morgen = DateTime.Today.AddDays(1).AddHours(10);
        var (service, repo, id) = await MetReservering(MetaApparaatSubTypes.Snijder, morgen, morgen.AddHours(1));

        await Assert.ThrowsAsync<ReserveringGeweigerdException>(
            () => service.RegistreerGebruikAsync(id, morgen, morgen.AddHours(1), 0, GebruikerEnums.Student));

        Assert.False(repo.Data.Single().IsGeregistreerd);
    }

    [Fact]
    public async Task WerkelijkeEindtijdVoorBegintijd_WordtGeweigerd()
    {
        var (service, repo, id) = await MetReservering(MetaApparaatSubTypes.Snijder, Verleden(10), Verleden(12));

        await AssertGeweigerd(() => service.RegistreerGebruikAsync(id, Verleden(11), Verleden(10), 0, GebruikerEnums.Student));

        Assert.False(repo.Data.Single().IsGeregistreerd);
    }

    [Fact]
    public async Task NegatiefAantalGram_WordtGeweigerd()
    {
        var (service, repo, id) = await MetReservering(MetaApparaatSubTypes.Printer, Verleden(10), Verleden(12));

        await AssertGeweigerd(() => service.RegistreerGebruikAsync(id, Verleden(10), Verleden(11), -5, GebruikerEnums.Student));

        Assert.False(repo.Data.Single().IsGeregistreerd);
    }
}
