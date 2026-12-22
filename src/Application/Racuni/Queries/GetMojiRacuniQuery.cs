using Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Racuni.Queries;

public record GetMojiRacuniQuery(string KorisnikId) : IRequest<List<RacunDto>>;

public class GetMojiRacuniQueryHandler : IRequestHandler<GetMojiRacuniQuery, List<RacunDto>>
{
    private readonly IMojBasketContext context;

    public GetMojiRacuniQueryHandler(IMojBasketContext context) => this.context = context;

    public async Task<List<RacunDto>> Handle(GetMojiRacuniQuery request, CancellationToken cancellationToken)
    {
        return await context.Racuni
            .AsNoTracking()
            .Where(r => r.KorisnikId == request.KorisnikId)
            .OrderByDescending(r => r.Datum)
            .Select(r => new RacunDto(
                r.Kod, r.UtakmicaId, r.Utakmica!.Domacin, r.Utakmica.Gost, r.Utakmica.Dvorana, r.Utakmica.Pocetak,
                r.Korisnik!.Ime + " " + r.Korisnik.Prezime,
                r.Karte.OrderBy(k => k.Id)
                    .Select(k => new KartaDto(k.SjedisteOznaka, k.Sjediste!.Zona!.Naziv, k.Cena)).ToList(),
                r.Ukupno, r.Datum))
            .ToListAsync(cancellationToken);
    }
}
