using Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Utakmice.Queries;

public record GetSlobodnoQuery : IRequest<List<SlobodnoDto>>;

public class GetSlobodnoQueryHandler : IRequestHandler<GetSlobodnoQuery, List<SlobodnoDto>>
{
    private readonly IMojBasketContext context;
    private readonly TimeProvider time;

    public GetSlobodnoQueryHandler(IMojBasketContext context, TimeProvider time)
    {
        this.context = context;
        this.time = time;
    }

    public async Task<List<SlobodnoDto>> Handle(GetSlobodnoQuery request, CancellationToken cancellationToken)
    {
        var sada = time.GetUtcNow().UtcDateTime;
        var ukupno = await context.Sjedista.CountAsync(cancellationToken);

        return await context.Utakmice
            .AsNoTracking()
            .OrderBy(u => u.Pocetak)
            .Select(u => new SlobodnoDto(
                u.Id,
                ukupno - u.Karte.Count() - u.Rezervacije.Count(r => r.Istice > sada)))
            .ToListAsync(cancellationToken);
    }
}
