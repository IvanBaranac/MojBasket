using Application.Abstractions;
using Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Sala.Queries;

public record GetStanjeSaleQuery(int UtakmicaId) : IRequest<StanjeSaleDto>;

public class GetStanjeSaleQueryHandler : IRequestHandler<GetStanjeSaleQuery, StanjeSaleDto>
{
    private readonly IMojBasketContext context;
    private readonly TimeProvider time;

    public GetStanjeSaleQueryHandler(IMojBasketContext context, TimeProvider time)
    {
        this.context = context;
        this.time = time;
    }

    public async Task<StanjeSaleDto> Handle(GetStanjeSaleQuery request, CancellationToken cancellationToken)
    {
        if (!await context.Utakmice.AnyAsync(u => u.Id == request.UtakmicaId, cancellationToken))
        {
            throw new NotFoundException($"Utakmica {request.UtakmicaId} ne postoji.");
        }

        var sada = time.GetUtcNow().UtcDateTime;

        var prodana = await context.Karte
            .AsNoTracking()
            .Where(k => k.UtakmicaId == request.UtakmicaId)
            .Select(k => k.SjedisteOznaka)
            .ToArrayAsync(cancellationToken);

        var rezervisana = await context.Rezervacije
            .AsNoTracking()
            .Where(r => r.UtakmicaId == request.UtakmicaId && r.Istice > sada)
            .Select(r => new RezervisanoSjedisteDto(r.SjedisteOznaka, r.KorisnikId, r.Istice))
            .ToListAsync(cancellationToken);

        return new StanjeSaleDto(prodana, rezervisana);
    }
}
