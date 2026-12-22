using Domain;
using Microsoft.EntityFrameworkCore;

namespace Application.Abstractions;

public interface IMojBasketContext
{
    DbSet<Takmicenje> Takmicenja { get; }
    DbSet<Zona> Zone { get; }
    DbSet<Sjediste> Sjedista { get; }
    DbSet<Utakmica> Utakmice { get; }
    DbSet<Tag> Tagovi { get; }
    DbSet<Atribut> Atributi { get; }
    DbSet<UtakmicaAtribut> UtakmicaAtributi { get; }
    DbSet<Rezervacija> Rezervacije { get; }
    DbSet<Racun> Racuni { get; }
    DbSet<Karta> Karte { get; }
    DbSet<Korisnik> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
