using Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Sala.Queries;

public record GetSjedistaQuery : IRequest<List<SjedisteDto>>;

public class GetSjedistaQueryHandler : IRequestHandler<GetSjedistaQuery, List<SjedisteDto>>
{
    private readonly IMojBasketContext context;

    public GetSjedistaQueryHandler(IMojBasketContext context) => this.context = context;

    public async Task<List<SjedisteDto>> Handle(GetSjedistaQuery request, CancellationToken cancellationToken)
    {
        return await context.Sjedista
            .AsNoTracking()
            .OrderBy(s => s.Red).ThenBy(s => s.Broj)
            .Select(s => new SjedisteDto(s.Oznaka, s.Red, s.Broj, s.ZonaKod, s.Zona!.Naziv, s.Zona.Cena))
            .ToListAsync(cancellationToken);
    }
}
