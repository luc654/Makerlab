using Makerlab.Application.Reserveringen;
using Makerlab.Domain.Apparaten;

namespace Makerlab.Domain.Tests.ReserveringenTest;

/// <summary>
/// R1 test, a new reservation may not overlap another
/// </summary>
public class ReserveringServiceTest
{
    private const string Geaccepteerd = "Reservation made";
    private const string Geweigerd = "Reservation failed due to overlapping";

    private const int UserId = 1;

    // Fixed date, so the tests give the same result every time they run.
    private static DateTime Om(int uur, int minuut = 0) => new(2027, 1, 10, uur, minuut, 0);
    
    /// <summary>
    /// Initialize ReserveringService with existing apparaat (the tested apparaat)
    /// </summary>
    /// <param name="apparaat"></param>
    /// <returns></returns>
    private static ReserveringService ServiceMetBestaandeReservering(Apparaat apparaat)
    {
        var service = new ReserveringService();
        service.makeReservation(UserId, apparaat, Om(10), Om(12));
        return service;
    }

    [Fact]
    public void EersteReservering_WordtGeaccepteerd()
    {
        // Arrange
        var service = new ReserveringService();
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");

        // Act
        var resultaat = service.makeReservation(UserId, snijder, Om(10), Om(12));

        // Assert
        Assert.StartsWith(Geaccepteerd, resultaat);
    }

    [Fact]
    public void VolledigErvoor_WordtGeaccepteerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = ServiceMetBestaandeReservering(snijder);

        var resultaat = service.makeReservation(UserId, snijder, Om(8), Om(9));   // 08:00 - 09:00

        Assert.StartsWith(Geaccepteerd, resultaat);
    }

    [Fact]
    public void VolledigErna_WordtGeaccepteerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = ServiceMetBestaandeReservering(snijder);

        var resultaat = service.makeReservation(UserId, snijder, Om(13), Om(14)); // 13:00 - 14:00

        Assert.StartsWith(Geaccepteerd, resultaat);
    }

    [Fact]
    public void GedeeltelijkeOverlapAanHetEind_WordtGeweigerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = ServiceMetBestaandeReservering(snijder);

        var resultaat = service.makeReservation(UserId, snijder, Om(11), Om(13)); // 11:00 - 13:00

        Assert.Equal(Geweigerd, resultaat);
    }

    [Fact]
    public void GedeeltelijkeOverlapAanHetBegin_WordtGeweigerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = ServiceMetBestaandeReservering(snijder);

        var resultaat = service.makeReservation(UserId, snijder, Om(9), Om(11));  // 09:00 - 11:00

        Assert.Equal(Geweigerd, resultaat);
    }

    [Fact]
    public void VolledigBinnenBestaande_WordtGeweigerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = ServiceMetBestaandeReservering(snijder);

        var resultaat = service.makeReservation(UserId, snijder, Om(10, 30), Om(11, 30)); // 10:30 - 11:30

        Assert.Equal(Geweigerd, resultaat);
    }

    [Fact]
    public void VolledigOmBestaandeHeen_WordtGeweigerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = ServiceMetBestaandeReservering(snijder);

        var resultaat = service.makeReservation(UserId, snijder, Om(9), Om(13));  // 09:00 - 13:00

        Assert.Equal(Geweigerd, resultaat);
    }

    [Fact]
    public void ExactHetzelfdeTijdvak_WordtGeweigerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = ServiceMetBestaandeReservering(snijder);

        var resultaat = service.makeReservation(UserId, snijder, Om(10), Om(12)); // 10:00 - 12:00

        Assert.Equal(Geweigerd, resultaat);
    }

    // Boundary values: touching the existing reservation is allowed.

    [Fact]
    public void AansluitendErna_WordtGeaccepteerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = ServiceMetBestaandeReservering(snijder);

        var resultaat = service.makeReservation(UserId, snijder, Om(12), Om(13)); // starts exactly at 12:00

        Assert.StartsWith(Geaccepteerd, resultaat);
    }

    [Fact]
    public void AansluitendErvoor_WordtGeaccepteerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = ServiceMetBestaandeReservering(snijder);

        var resultaat = service.makeReservation(UserId, snijder, Om(9), Om(10));  // ends exactly at 10:00

        Assert.StartsWith(Geaccepteerd, resultaat);
    }

    [Fact]
    public void EenMinuutOverlap_WordtGeweigerd()
    {
        var snijder = new Snijder("Lasersnijder 1", "Werkplaats A");
        var service = ServiceMetBestaandeReservering(snijder);

        var resultaat = service.makeReservation(UserId, snijder, Om(11, 59), Om(13)); // starts 1 minute too early

        Assert.Equal(Geweigerd, resultaat);
    }
    
    // TODO add tests with margin times like VR set with margin of 15 minutes either side
}
