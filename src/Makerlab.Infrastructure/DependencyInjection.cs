using Makerlab.Application.Apparaten;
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

        // Repositories: "when someone asks for IApparaatRepository, give them an ApparaatRepository"
        services.AddScoped<IApparaatRepository, ApparaatRepository>();

        return services;
    }
}
