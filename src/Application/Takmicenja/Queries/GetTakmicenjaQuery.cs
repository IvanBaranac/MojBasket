using Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Takmicenja.Queries;

public record GetTakmicenjaQuery : IRequest<List<TakmicenjeDto>>;

public class GetTakmicenjaQueryHandler : IRequestHandler<GetTakmicenjaQuery, List<TakmicenjeDto>>
{
    private readonly IMojBasketContext context;

    public GetTakmicenjaQueryHandler(IMojBasketContext context) => this.context = context;

    public async Task<List<TakmicenjeDto>> Handle(GetTakmicenjaQuery request, CancellationToken cancellationToken)
    {
        return await context.Takmicenja
            .OrderBy(t => t.Naziv)
            .Select(t => new TakmicenjeDto(t.Kod, t.Naziv))
            .ToListAsync(cancellationToken);
    }
}
