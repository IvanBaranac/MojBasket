# Moj Basket

Prodaja karata za košarkaške utakmice: kupci biraju sedišta na mapi hale (rezervacija 30 s, najviše 6), potvrđuju kupovinu u dijalogu (Da/Ne) i dobijaju PDF račun, a ostali kupci promene vide odmah (SignalR). Cene su u evrima (€). Administrator vodi utakmice, a brisanje se potvrđuje dijalogom (Da/Ne). Projektna dokumentacija je u fajlu `Moj Basket projektna dokumentacija.docx`, a objašnjenje svake linije koda u fajlu `Moj Basket objasnjenje koda.docx`.

## Pokretanje

Potreban je .NET 10 SDK.

```bash
dotnet run --project src/MojBasket        # http://localhost:5050
```

Baza (`basket.db`, SQLite) se pravi sama pri prvom pokretanju: primenjuju se migracije, upisuju početni podaci i korisnici.

| Uloga | Email | Lozinka |
|---|---|---|
| Admin | admin@mojbasket.com | Admin123 |
| Korisnik | ivan.baranac@gmail.com | ivan1234 |
| Korisnik | veljko.bodiroga@gmail.com | veljko123 |
| Korisnik | tatjana.stojanovic@gmail.com | tatjana123 |

Novi kupac se može registrovati na `/registracija`.
