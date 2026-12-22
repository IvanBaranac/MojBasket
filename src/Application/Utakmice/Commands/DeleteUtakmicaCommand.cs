using Application.Abstractions;
using Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Utakmice.Commands;

public record DeleteUtakmicaCommand(int Id) : IRequest;

public class DeleteUtakmicaCommandHandler : IRequestHandler<DeleteUtakmicaCommand>
{
    private readonly IMojBasketContext context;
    private readonly IObavestavac obavestavac;

    public DeleteUtakmicaCommandHandler(IMojBasketContext context, IObavestavac obavestavac)
    {
        this.context = context;
        this.obavestavac = obavestavac;
    }

    public async Task Handle(DeleteUtakmicaCommand request, CancellationToken cancellationToken)
    {
        var utakmica = await context.Utakmice.SingleOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
        if (utakmica is null)
        {
            throw new NotFoundException($"Utakmica {request.Id} ne postoji.");
        }

        if (await context.Karte.AnyAsync(k => k.UtakmicaId == request.Id, cancellationToken))
        {
            throw new ConflictException("Za utakmicu postoje prodate karte. Brisanje nije dozvoljeno.");
        }

        context.Utakmice.Remove(utakmica);
        await context.SaveChangesAsync(cancellationToken);
        obavestavac.Promenjeno(request.Id);
    }
}
