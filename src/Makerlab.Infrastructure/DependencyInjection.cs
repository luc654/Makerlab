using Makerlab.Application.Apparaten;
using Makerlab.Application.Reserveringen;
using Makerlab.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Makerlab.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContextFactory<MakerLabDBContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IApparaatRepository, ApparaatRepository>();
        services.AddScoped<IReserveringRepository, ReserveringRepository>();

        return services;
    }
}
