using Application.Abstractions;
using Application.Exceptions;
using Application.Tagovi;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Utakmice.Queries;

public record GetUtakmicaQuery(int Id) : IRequest<UtakmicaDetaljiDto>;

public class GetUtakmicaQueryHandler : IRequestHandler<GetUtakmicaQuery, UtakmicaDetaljiDto>
{
    private readonly IMojBasketContext context;
    private readonly TimeProvider time;

    public GetUtakmicaQueryHandler(IMojBasketContext context, TimeProvider time)
    {
        this.context = context;
        this.time = time;
    }

    public async Task<UtakmicaDetaljiDto> Handle(GetUtakmicaQuery request, CancellationToken cancellationToken)
    {
        var sada = time.GetUtcNow().UtcDateTime;
        var ukupno = await context.Sjedista.CountAsync(cancellationToken);

        var utakmica = await context.Utakmice
            .AsNoTracking()
            .Where(u => u.Id == request.Id)
            .Select(u => new UtakmicaDetaljiDto(
                u.Id, u.Domacin, u.Gost, u.Dvorana, u.Pocetak,
                u.TakmicenjeKod, u.Takmicenje!.Naziv,
                u.Tagovi.OrderBy(t => t.Naziv).Select(t => new TagDto(t.Id, t.Naziv)).ToList(),
                u.UtakmicaAtributi.OrderBy(a => a.Atribut!.Naziv)
                    .Select(a => new AtributDto(a.Atribut!.Naziv, a.Vrednost)).ToList(),
                ukupno - u.Karte.Count() - u.Rezervacije.Count(r => r.Istice > sada),
                ukupno))
            .SingleOrDefaultAsync(cancellationToken);

        return utakmica ?? throw new NotFoundException($"Utakmica {request.Id} ne postoji.");
    }
}
