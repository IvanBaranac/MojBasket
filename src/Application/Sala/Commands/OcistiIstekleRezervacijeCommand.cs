using Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Sala.Commands;

public record OcistiIstekleRezervacijeCommand : IRequest<int>;

public class OcistiIstekleRezervacijeCommandHandler : IRequestHandler<OcistiIstekleRezervacijeCommand, int>
{
    private readonly IMojBasketContext context;
    private readonly IObavestavac obavestavac;
    private readonly TimeProvider time;

    public OcistiIstekleRezervacijeCommandHandler(IMojBasketContext context, IObavestavac obavestavac, TimeProvider time)
    {
        this.context = context;
        this.obavestavac = obavestavac;
        this.time = time;
    }

    public async Task<int> Handle(OcistiIstekleRezervacijeCommand request, CancellationToken cancellationToken)
    {
        var sada = time.GetUtcNow().UtcDateTime;

        var utakmice = await context.Rezervacije
            .Where(r => r.Istice <= sada)
            .Select(r => r.UtakmicaId)
            .Distinct()
            .ToListAsync(cancellationToken);
        if (utakmice.Count == 0) return 0;

        var obrisano = await context.Rezervacije
            .Where(r => r.Istice <= sada)
            .ExecuteDeleteAsync(cancellationToken);

        foreach (var id in utakmice) obavestavac.Promenjeno(id);
        return obrisano;
    }
}
