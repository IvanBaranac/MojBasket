using Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Sala.Commands;

public record OtkaziRezervacijuCommand(int UtakmicaId, string KorisnikId, string Oznaka) : IRequest;

public class OtkaziRezervacijuCommandHandler : IRequestHandler<OtkaziRezervacijuCommand>
{
    private readonly IMojBasketContext context;
    private readonly IObavestavac obavestavac;

    public OtkaziRezervacijuCommandHandler(IMojBasketContext context, IObavestavac obavestavac)
    {
        this.context = context;
        this.obavestavac = obavestavac;
    }

    public async Task Handle(OtkaziRezervacijuCommand request, CancellationToken cancellationToken)
    {
        var obrisano = await context.Rezervacije
            .Where(r => r.UtakmicaId == request.UtakmicaId && r.SjedisteOznaka == request.Oznaka && r.KorisnikId == request.KorisnikId)
            .ExecuteDeleteAsync(cancellationToken);

        if (obrisano > 0) obavestavac.Promenjeno(request.UtakmicaId);
    }
}
