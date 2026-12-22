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

## Struktura (Onion arhitektura)

```
src/Domain          entiteti (Utakmica, Sjediste, Rezervacija, Racun, Karta, Korisnik ...)
src/Application     CQRS (MediatR), validatori (FluentValidation), izuzeci, interfejsi (IMojBasketContext)
src/Infrastructure  EF Core + SQLite, migracije, seed, Identity, JWT, PDF računa
src/MojBasket       web: REST kontroleri, Blazor stranice, SignalR hub, pozadinski poslovi
src/Test            program za merenje (polling / signalr / prekid / kapacitet)
```

Metodologija: vertikalni isečci po funkcionalnosti (Utakmice, Sala, Racuni, Takmicenja, Tagovi, Auth), komande i upiti odvojeno (CQRS), greške kroz izuzetke koje `GlobalExceptionHandler` pretvara u 400/401/404/409. Repository i Unit of Work nisu uvedeni (opcioni): `DbSet` je repozitorijum, `SaveChanges` je jedinica posla.

## REST API

Testni zahtevi su u `src/MojBasket/MojBasket.http`. Prijava `POST /api/auth/login` vraća JWT (`Authorization: Bearer ...`).

| Ruta | Opis | Ko |
|---|---|---|
| `POST /api/auth/login`, `/api/auth/register` | prijava, registracija | svi |
| `GET /api/utakmice/v1?tim&takmicenje&tag&samoSlobodne` | pretraga | prijavljeni |
| `GET /api/utakmice/v1/{id}`, `/slobodno`, `/{id}/slobodna-mesta`, `/{id}/sala` | pregled | prijavljeni |
| `POST/DELETE /api/utakmice/v1/{id}/rezervacije/{oznaka}` | izbor / otkazivanje sedišta | prijavljeni |
| `POST /api/utakmice/v1/{id}/kupi` | kupovina | prijavljeni |
| `POST/PUT/DELETE /api/utakmice/v1` | upravljanje utakmicama | Admin |
| `GET /api/takmicenja`, `/api/takmicenja/{kod}/utakmice`, `/api/tagovi` | šifarnici | prijavljeni |
| `GET /api/racuni/v1`, `/{kod}/pdf` | računi | prijavljeni (svoje) |

SignalR: `/hub/utakmice` (`Prati(id)` vraća nedostupna sedišta, server šalje `StanjePromenjeno`). Za WebSocket se token šalje kao `?access_token=`. Jednostavan prikaz: `/uzivo.html` (prijavi se prvo u aplikaciju).

## Merenja

```bash
dotnet publish src/MojBasket -c Release -o out
cd out && PORT=5060 dotnet MojBasket.dll            # drugi terminal:
dotnet run --project src/Test -- polling http://localhost:5060
dotnet run --project src/Test -- signalr http://localhost:5060
dotnet run --project src/Test -- prekid http://localhost:5060
dotnet run --project src/Test -- kapacitet http://localhost:5060 1000
```

Svaki scenario koristi drugu utakmicu; pre nove serije obriši `basket.db`. Rezultati na 2 jezgra: polling 1499 zahteva / 1040 ms prosečno kašnjenje, SignalR 0 zahteva / 9 ms, 1000 konekcija / 31 ms (p95 90 ms).

## Vercel / Docker

`Dockerfile.vercel` gradi celo rešenje i pokreće aplikaciju na portu iz `PORT`. Na serveru postavi:

- `Jwt__Key`: tajni ključ, najmanje 32 znaka (obavezno promeniti)
- `AdminUser__Password`: lozinka administratora (obavezno promeniti)
- `DB_PATH`: putanja SQLite fajla (podrazumevano `/tmp/basket.db`; na Vercelu se podaci gube pri hladnom startu, za trajne podatke treba disk)

SQLite je izabran jer LocalDB ne postoji na Vercelu; promena baze zahteva samo izmenu `Infrastructure/DependencyInjection.cs` i nove migracije.

## Migracije

```bash
dotnet tool install --global dotnet-ef --version 10.0.16
dotnet ef migrations add Naziv --project src/Infrastructure
```
