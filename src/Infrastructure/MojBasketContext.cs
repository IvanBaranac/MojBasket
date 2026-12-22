using Application.Abstractions;
using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class MojBasketContext : IdentityDbContext<Korisnik>, IMojBasketContext
{
    public MojBasketContext(DbContextOptions<MojBasketContext> options) : base(options)
    {
    }

    public DbSet<Takmicenje> Takmicenja { get; set; } = null!;
    public DbSet<Zona> Zone { get; set; } = null!;
    public DbSet<Sjediste> Sjedista { get; set; } = null!;
    public DbSet<Utakmica> Utakmice { get; set; } = null!;
    public DbSet<Tag> Tagovi { get; set; } = null!;
    public DbSet<Atribut> Atributi { get; set; } = null!;
    public DbSet<UtakmicaAtribut> UtakmicaAtributi { get; set; } = null!;
    public DbSet<Rezervacija> Rezervacije { get; set; } = null!;
    public DbSet<Racun> Racuni { get; set; } = null!;
    public DbSet<Karta> Karte { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Korisnik>(e =>
        {
            e.Property(k => k.Ime).HasMaxLength(50);
            e.Property(k => k.Prezime).HasMaxLength(50);
        });

        modelBuilder.Entity<Takmicenje>(e =>
        {
            e.HasKey(t => t.Kod);
            e.Property(t => t.Kod).HasMaxLength(20).ValueGeneratedNever();
            e.Property(t => t.Naziv).IsRequired().HasMaxLength(100);
            e.HasIndex(t => t.Naziv).IsUnique();
        });

        modelBuilder.Entity<Zona>(e =>
        {
            e.HasKey(z => z.Kod);
            e.Property(z => z.Kod).HasMaxLength(20).ValueGeneratedNever();
            e.Property(z => z.Naziv).IsRequired().HasMaxLength(50);
            e.ToTable(t => t.HasCheckConstraint("CK_Zona_Cena", "Cena > 0"));
        });

        modelBuilder.Entity<Sjediste>(e =>
        {
            e.HasKey(s => s.Oznaka);
            e.Property(s => s.Oznaka).HasMaxLength(4).ValueGeneratedNever();
            e.HasOne(s => s.Zona).WithMany(z => z.Sjedista)
                .HasForeignKey(s => s.ZonaKod).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Utakmica>(e =>
        {
            e.Property(u => u.Domacin).IsRequired().HasMaxLength(100);
            e.Property(u => u.Gost).IsRequired().HasMaxLength(100);
            e.Property(u => u.Dvorana).IsRequired().HasMaxLength(100);
            e.ToTable(t => t.HasCheckConstraint("CK_Utakmica_RazlicitiTimovi", "Domacin <> Gost"));

            e.HasIndex(u => new { u.Dvorana, u.Pocetak }).IsUnique();

            e.HasOne(u => u.Takmicenje).WithMany(t => t.Utakmice)
                .HasForeignKey(u => u.TakmicenjeKod).OnDelete(DeleteBehavior.Restrict);

            e.HasMany(u => u.Tagovi).WithMany(t => t.Utakmice)
                .UsingEntity(j => j.HasData(
                    new { TagoviId = 1, UtakmiceId = 1 },
                    new { TagoviId = 2, UtakmiceId = 1 },
                    new { TagoviId = 3, UtakmiceId = 3 }));
        });

        modelBuilder.Entity<Tag>(e =>
        {
            e.Property(t => t.Naziv).IsRequired().HasMaxLength(50);
            e.HasIndex(t => t.Naziv).IsUnique();
        });

        modelBuilder.Entity<Atribut>(e =>
        {
            e.Property(a => a.Naziv).IsRequired().HasMaxLength(50);
            e.HasIndex(a => a.Naziv).IsUnique();
        });

        modelBuilder.Entity<UtakmicaAtribut>(e =>
        {
            e.HasKey(ua => new { ua.UtakmicaId, ua.AtributId });
            e.Property(ua => ua.Vrednost).IsRequired().HasMaxLength(200);
            e.HasOne(ua => ua.Utakmica).WithMany(u => u.UtakmicaAtributi)
                .HasForeignKey(ua => ua.UtakmicaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(ua => ua.Atribut).WithMany(a => a.UtakmicaAtributi)
                .HasForeignKey(ua => ua.AtributId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Rezervacija>(e =>
        {
            e.Property(r => r.SjedisteOznaka).HasMaxLength(4);
            e.HasIndex(r => new { r.UtakmicaId, r.SjedisteOznaka }).IsUnique();
            e.HasIndex(r => r.Istice);
            e.HasOne(r => r.Utakmica).WithMany(u => u.Rezervacije)
                .HasForeignKey(r => r.UtakmicaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Sjediste).WithMany()
                .HasForeignKey(r => r.SjedisteOznaka).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Korisnik).WithMany()
                .HasForeignKey(r => r.KorisnikId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Racun>(e =>
        {
            e.HasKey(r => r.Kod);
            e.Property(r => r.Kod).HasMaxLength(10).ValueGeneratedNever();
            e.ToTable(t => t.HasCheckConstraint("CK_Racun_Ukupno", "Ukupno > 0"));
            e.HasOne(r => r.Korisnik).WithMany()
                .HasForeignKey(r => r.KorisnikId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Utakmica).WithMany()
                .HasForeignKey(r => r.UtakmicaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Karta>(e =>
        {
            e.Property(k => k.SjedisteOznaka).HasMaxLength(4);
            e.HasIndex(k => new { k.UtakmicaId, k.SjedisteOznaka }).IsUnique();
            e.ToTable(t => t.HasCheckConstraint("CK_Karta_Cena", "Cena > 0"));
            e.HasOne(k => k.Racun).WithMany(r => r.Karte)
                .HasForeignKey(k => k.RacunKod).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(k => k.Utakmica).WithMany(u => u.Karte)
                .HasForeignKey(k => k.UtakmicaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(k => k.Sjediste).WithMany()
                .HasForeignKey(k => k.SjedisteOznaka).OnDelete(DeleteBehavior.Restrict);
        });

        PocetniPodaci(modelBuilder);
    }

    private static void PocetniPodaci(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Zona>().HasData(
            new Zona { Kod = "vip", Naziv = "VIP", Cena = 60 },
            new Zona { Kod = "parter", Naziv = "Parter", Cena = 30 },
            new Zona { Kod = "tribina", Naziv = "Tribina", Cena = 15 });

        modelBuilder.Entity<Sjediste>().HasData(
            "ABCDEFGH".SelectMany(red => Enumerable.Range(1, 14).Select(broj => new Sjediste
            {
                Oznaka = $"{red}{broj}",
                Red = red,
                Broj = broj,
                ZonaKod = red <= 'B' ? "vip" : red <= 'E' ? "parter" : "tribina",
            })));

        modelBuilder.Entity<Takmicenje>().HasData(
            new Takmicenje { Kod = "aba", Naziv = "ABA liga" },
            new Takmicenje { Kod = "kup", Naziv = "Kup" },
            new Takmicenje { Kod = "prijateljska", Naziv = "Prijateljska utakmica" });

        modelBuilder.Entity<Tag>().HasData(
            new Tag { Id = 1, Naziv = "Derbi" },
            new Tag { Id = 2, Naziv = "TV prenos" },
            new Tag { Id = 3, Naziv = "Humanitarna" });

        modelBuilder.Entity<Atribut>().HasData(
            new Atribut { Id = 1, Naziv = "Kolo" },
            new Atribut { Id = 2, Naziv = "Televizija" },
            new Atribut { Id = 3, Naziv = "Sudije" });

        modelBuilder.Entity<Utakmica>().HasData(
            new Utakmica { Id = 1, Domacin = "Partizan", Gost = "Crvena zvezda", Dvorana = "Beogradska arena", Pocetak = new DateTime(2027, 1, 15, 20, 30, 0), TakmicenjeKod = "aba" },
            new Utakmica { Id = 2, Domacin = "Igokea", Gost = "Budućnost", Dvorana = "Sportska hala Laktaši", Pocetak = new DateTime(2027, 1, 18, 19, 0, 0), TakmicenjeKod = "aba" },
            new Utakmica { Id = 3, Domacin = "Bosna", Gost = "Cedevita Olimpija", Dvorana = "Skenderija", Pocetak = new DateTime(2027, 1, 22, 18, 0, 0), TakmicenjeKod = "kup" },
            new Utakmica { Id = 4, Domacin = "FMP", Gost = "Zadar", Dvorana = "Železnik", Pocetak = new DateTime(2027, 1, 25, 17, 0, 0), TakmicenjeKod = "aba" });

        modelBuilder.Entity<UtakmicaAtribut>().HasData(
            new UtakmicaAtribut { UtakmicaId = 1, AtributId = 1, Vrednost = "15" },
            new UtakmicaAtribut { UtakmicaId = 1, AtributId = 2, Vrednost = "Arena Sport 1" },
            new UtakmicaAtribut { UtakmicaId = 1, AtributId = 3, Vrednost = "Ilić, Marić, Stanić" },
            new UtakmicaAtribut { UtakmicaId = 2, AtributId = 1, Vrednost = "16" },
            new UtakmicaAtribut { UtakmicaId = 3, AtributId = 2, Vrednost = "Arena Sport 2" },
            new UtakmicaAtribut { UtakmicaId = 4, AtributId = 1, Vrednost = "16" });
    }
}
