using Application.Abstractions;
using Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Sala.Queries;

public record GetNedostupnaQuery(int UtakmicaId) : IRequest<string[]>;

public class GetNedostupnaQueryHandler : IRequestHandler<GetNedostupnaQuery, string[]>
{
    private readonly IMojBasketContext context;
    private readonly TimeProvider time;

    public GetNedostupnaQueryHandler(IMojBasketContext context, TimeProvider time)
    {
        this.context = context;
        this.time = time;
    }

    public async Task<string[]> Handle(GetNedostupnaQuery request, CancellationToken cancellationToken)
    {
        if (!await context.Utakmice.AnyAsync(u => u.Id == request.UtakmicaId, cancellationToken))
        {
            throw new NotFoundException($"Utakmica {request.UtakmicaId} ne postoji.");
        }

        var sada = time.GetUtcNow().UtcDateTime;

        var prodana = context.Karte
            .Where(k => k.UtakmicaId == request.UtakmicaId)
            .Select(k => k.SjedisteOznaka);
        var rezervisana = context.Rezervacije
            .Where(r => r.UtakmicaId == request.UtakmicaId && r.Istice > sada)
            .Select(r => r.SjedisteOznaka);

        return await prodana.Union(rezervisana).AsNoTracking().ToArrayAsync(cancellationToken);
    }
}
