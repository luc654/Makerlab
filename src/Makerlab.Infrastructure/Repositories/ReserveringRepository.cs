using Makerlab.Application.Reserveringen;
using Makerlab.Domain.Reservering;
using Microsoft.EntityFrameworkCore;

namespace Makerlab.Infrastructure.Repositories;

public class ReserveringRepository : IReserveringRepository
{
    private readonly IDbContextFactory<MakerLabDBContext> _factory;

    public ReserveringRepository(IDbContextFactory<MakerLabDBContext> factory)
    {
        _factory = factory;
    }

    public async Task<List<Reservering>> AlleAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Reserveringen
            .Include(r => r.apparaat)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Reservering?> HaalOpAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Reserveringen
            .Include(r => r.apparaat)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.id == id);
    }

    public async Task VoegToeAsync(Reservering reservering)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Attach(reservering.apparaat);    
        db.Reserveringen.Add(reservering);
        await db.SaveChangesAsync();
    }

    public async Task BijwerkenAsync(Reservering apparaat)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Reserveringen.Update(apparaat);   
        await db.SaveChangesAsync();
    }

    public async Task<bool> VerwijderAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var aantal = await db.Reserveringen.Where(a => a.id == id).ExecuteDeleteAsync();
        return aantal > 0;
    }
}