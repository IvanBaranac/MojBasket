using Application.Abstractions;
using Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Takmicenja.Queries;

public record GetTakmicenjeUtakmiceQuery(string Kod) : IRequest<TakmicenjeUtakmiceDto>;

public class GetTakmicenjeUtakmiceQueryHandler : IRequestHandler<GetTakmicenjeUtakmiceQuery, TakmicenjeUtakmiceDto>
{
    private readonly IMojBasketContext context;

    public GetTakmicenjeUtakmiceQueryHandler(IMojBasketContext context) => this.context = context;

    public async Task<TakmicenjeUtakmiceDto> Handle(GetTakmicenjeUtakmiceQuery request, CancellationToken cancellationToken)
    {
        var takmicenje = await context.Takmicenja.FindAsync([request.Kod], cancellationToken);
        if (takmicenje is null)
        {
            throw new NotFoundException($"Takmičenje '{request.Kod}' ne postoji.");
        }

        var utakmice = await context.Utakmice
            .Where(u => u.TakmicenjeKod == request.Kod)
            .OrderBy(u => u.Pocetak)
            .Select(u => new TakmicenjeUtakmicaItemDto(u.Id, u.Domacin, u.Gost, u.Pocetak))
            .ToListAsync(cancellationToken);

        return new TakmicenjeUtakmiceDto(takmicenje.Kod, takmicenje.Naziv, utakmice);
    }
}
