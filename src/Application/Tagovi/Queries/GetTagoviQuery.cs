using Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Tagovi.Queries;

public record GetTagoviQuery : IRequest<List<TagDto>>;

public class GetTagoviQueryHandler : IRequestHandler<GetTagoviQuery, List<TagDto>>
{
    private readonly IMojBasketContext context;

    public GetTagoviQueryHandler(IMojBasketContext context) => this.context = context;

    public async Task<List<TagDto>> Handle(GetTagoviQuery request, CancellationToken cancellationToken)
    {
        return await context.Tagovi
            .OrderBy(t => t.Naziv)
            .Select(t => new TagDto(t.Id, t.Naziv))
            .ToListAsync(cancellationToken);
    }
}
