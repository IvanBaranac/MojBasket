using Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Seed;

public static class IdentitySeeder
{
    private static readonly (string Ime, string Prezime, string Email, string Lozinka)[] DemoKorisnici =
    [
        ("Veljko", "Bodiroga", "veljko.bodiroga@gmail.com", "veljko123"),
        ("Ivan", "Baranac", "ivan.baranac@gmail.com", "ivan1234"),
        ("Tatjana", "Stojanović", "tatjana.stojanovic@gmail.com", "tatjana123"),
    ];

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<Korisnik>>();
        var log = services.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");

        foreach (var uloga in new[] { Uloge.Admin, Uloge.Korisnik })
        {
            if (!await roleManager.RoleExistsAsync(uloga))
            {
                await roleManager.CreateAsync(new IdentityRole(uloga));
            }
        }

        var adminEmail = configuration["AdminUser:Email"];
        var adminLozinka = configuration["AdminUser:Password"];
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminLozinka))
        {
            await NapraviAkoNePostoji(userManager, log, "Admin", "Sistema", adminEmail, adminLozinka, Uloge.Admin);
        }

        foreach (var (ime, prezime, email, lozinka) in DemoKorisnici)
        {
            await NapraviAkoNePostoji(userManager, log, ime, prezime, email, lozinka, Uloge.Korisnik);
        }
    }

    private static async Task NapraviAkoNePostoji(UserManager<Korisnik> userManager, ILogger log,
        string ime, string prezime, string email, string lozinka, string uloga)
    {
        if (await userManager.FindByEmailAsync(email) is not null) return;

        var korisnik = new Korisnik { UserName = email, Email = email, Ime = ime, Prezime = prezime };
        var rezultat = await userManager.CreateAsync(korisnik, lozinka);
        if (!rezultat.Succeeded)
        {
            log.LogError("Korisnik {Email} nije napravljen: {Greske}", email,
                string.Join("; ", rezultat.Errors.Select(e => e.Description)));
            return;
        }
        await userManager.AddToRoleAsync(korisnik, uloga);
    }
}
