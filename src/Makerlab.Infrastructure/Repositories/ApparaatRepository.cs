using Makerlab.Application.Apparaten;
using Makerlab.Domain.Apparaten;
using Microsoft.EntityFrameworkCore;

namespace Makerlab.Infrastructure.Repositories;

/// <summary>
/// ApparaatService communicates with this file
/// Has access to the DB context. Inherits functionality from the IAPparaatRepository living in App
/// </summary>
public class ApparaatRepository : IApparaatRepository
{
    private readonly IDbContextFactory<MakerLabDBContext> _factory;

    public ApparaatRepository(IDbContextFactory<MakerLabDBContext> factory)
    {
        _factory = factory;
    }

    public async Task<List<Apparaat>> AlleAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Apparaten.AsNoTracking().ToListAsync();
    }

    public async Task<Apparaat?> HaalOpAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Apparaten.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task VoegToeAsync(Apparaat apparaat)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Apparaten.Add(apparaat);
        await db.SaveChangesAsync();
    }

    public async Task BijwerkenAsync(Apparaat apparaat)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Apparaten.Update(apparaat);   
        await db.SaveChangesAsync();
    }

    public async Task<bool> VerwijderAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var aantal = await db.Apparaten.Where(a => a.Id == id).ExecuteDeleteAsync();
        return aantal > 0;
    }
}
