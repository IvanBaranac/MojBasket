using Application.Abstractions;
using Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Sala.Queries;

public record GetSlobodnaSjedistaQuery(int UtakmicaId) : IRequest<string[]>;

public class GetSlobodnaSjedistaQueryHandler : IRequestHandler<GetSlobodnaSjedistaQuery, string[]>
{
    private readonly IMojBasketContext context;
    private readonly TimeProvider time;

    public GetSlobodnaSjedistaQueryHandler(IMojBasketContext context, TimeProvider time)
    {
        this.context = context;
        this.time = time;
    }

    public async Task<string[]> Handle(GetSlobodnaSjedistaQuery request, CancellationToken cancellationToken)
    {
        if (!await context.Utakmice.AnyAsync(u => u.Id == request.UtakmicaId, cancellationToken))
        {
            throw new NotFoundException($"Utakmica {request.UtakmicaId} ne postoji.");
        }

        var sada = time.GetUtcNow().UtcDateTime;

        return await context.Sjedista
            .AsNoTracking()
            .Where(s => !context.Karte.Any(k => k.UtakmicaId == request.UtakmicaId && k.SjedisteOznaka == s.Oznaka)
                     && !context.Rezervacije.Any(r => r.UtakmicaId == request.UtakmicaId && r.SjedisteOznaka == s.Oznaka && r.Istice > sada))
            .OrderBy(s => s.Red).ThenBy(s => s.Broj)
            .Select(s => s.Oznaka)
            .ToArrayAsync(cancellationToken);
    }
}
