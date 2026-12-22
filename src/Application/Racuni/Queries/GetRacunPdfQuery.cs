using Application.Abstractions;
using Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Racuni.Queries;

public record GetRacunPdfQuery(string Kod, string KorisnikId) : IRequest<byte[]>;

public class GetRacunPdfQueryHandler : IRequestHandler<GetRacunPdfQuery, byte[]>
{
    private readonly IMojBasketContext context;
    private readonly IRacunPdfGenerator generator;

    public GetRacunPdfQueryHandler(IMojBasketContext context, IRacunPdfGenerator generator)
    {
        this.context = context;
        this.generator = generator;
    }

    public async Task<byte[]> Handle(GetRacunPdfQuery request, CancellationToken cancellationToken)
    {
        var racun = await context.Racuni
            .AsNoTracking()
            .Where(r => r.Kod == request.Kod && r.KorisnikId == request.KorisnikId)
            .Select(r => new RacunDto(
                r.Kod, r.UtakmicaId, r.Utakmica!.Domacin, r.Utakmica.Gost, r.Utakmica.Dvorana, r.Utakmica.Pocetak,
                r.Korisnik!.Ime + " " + r.Korisnik.Prezime,
                r.Karte.OrderBy(k => k.Id)
                    .Select(k => new KartaDto(k.SjedisteOznaka, k.Sjediste!.Zona!.Naziv, k.Cena)).ToList(),
                r.Ukupno, r.Datum))
            .SingleOrDefaultAsync(cancellationToken);

        if (racun is null)
        {
            throw new NotFoundException($"Račun {request.Kod} ne postoji.");
        }

        return generator.Napravi(racun);
    }
}
