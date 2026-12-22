using Application.Abstractions;
using Infrastructure.Authentication;
using Infrastructure.Dokumenti;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
        IConfiguration configuration, string contentRoot)
    {
        var putanja = PutanjaBaze.Odredi(configuration, contentRoot);

        services.AddDbContext<MojBasketContext>(o => o.UseSqlite($"Data Source={putanja}"));
        services.AddScoped<IMojBasketContext>(sp => sp.GetRequiredService<MojBasketContext>());

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.Sekcija));
        services.AddScoped<IJwtService, JwtTokenService>();
        services.AddSingleton<IRacunPdfGenerator, RacunPdfGenerator>();
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
