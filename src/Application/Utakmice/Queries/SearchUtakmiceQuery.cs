using Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Utakmice.Queries;

public record SearchUtakmiceQuery(
    string? Tim = null,
    string? Takmicenje = null,
    string? Tag = null,
    bool SamoSlobodne = false) : IRequest<List<UtakmicaListItemDto>>;

public class SearchUtakmiceQueryHandler : IRequestHandler<SearchUtakmiceQuery, List<UtakmicaListItemDto>>
{
    private readonly IMojBasketContext context;
    private readonly TimeProvider time;

    public SearchUtakmiceQueryHandler(IMojBasketContext context, TimeProvider time)
    {
        this.context = context;
        this.time = time;
    }

    public async Task<List<UtakmicaListItemDto>> Handle(SearchUtakmiceQuery request, CancellationToken cancellationToken)
    {
        var sada = time.GetUtcNow().UtcDateTime;
        var ukupno = await context.Sjedista.CountAsync(cancellationToken);

        var query = context.Utakmice.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Tim))
        {
            var uzorak = $"%{request.Tim.Trim()}%";
            query = query.Where(u => EF.Functions.Like(u.Domacin, uzorak) || EF.Functions.Like(u.Gost, uzorak));
        }
        if (!string.IsNullOrWhiteSpace(request.Takmicenje))
        {
            query = query.Where(u => u.TakmicenjeKod == request.Takmicenje);
        }
        if (!string.IsNullOrWhiteSpace(request.Tag))
        {
            query = query.Where(u => u.Tagovi.Any(t => t.Naziv == request.Tag));
        }
        if (request.SamoSlobodne)
        {
            query = query.Where(u => ukupno - u.Karte.Count() - u.Rezervacije.Count(r => r.Istice > sada) > 0);
        }

        return await query
            .OrderBy(u => u.Pocetak)
            .Select(u => new UtakmicaListItemDto(
                u.Id, u.Domacin, u.Gost, u.Dvorana, u.Pocetak,
                u.Takmicenje!.Naziv,
                u.Tagovi.OrderBy(t => t.Naziv).Select(t => t.Naziv).ToList(),
                ukupno - u.Karte.Count() - u.Rezervacije.Count(r => r.Istice > sada),
                ukupno))
            .ToListAsync(cancellationToken);
    }
}
