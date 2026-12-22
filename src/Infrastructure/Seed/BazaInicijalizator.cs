using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Seed;

public static class BazaInicijalizator
{
    public static async Task InicijalizujAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MojBasketContext>();

        await context.Database.MigrateAsync();

        await context.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;");

        await IdentitySeeder.SeedAsync(scope.ServiceProvider, configuration);
    }
}
