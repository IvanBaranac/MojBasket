using Application.Abstractions;
using Application.Exceptions;
using Domain;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Sala.Commands;

public record KupiKarteCommand(int UtakmicaId, string KorisnikId, string[]? Sjedista) : IRequest<KupovinaDto>;

public class KupiKarteCommandValidator : AbstractValidator<KupiKarteCommand>
{
    public KupiKarteCommandValidator()
    {
        RuleFor(x => x.UtakmicaId).GreaterThan(0).WithMessage("Utakmica nije izabrana.");
        RuleFor(x => x.KorisnikId).NotEmpty().WithMessage("Korisnik nije poznat.");
        RuleFor(x => x.Sjedista)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Izaberi bar jedno sedište.")
            .Must(s => s!.All(o => !string.IsNullOrWhiteSpace(o))).WithMessage("Oznaka sedišta ne sme biti prazna.")
            .Must(s => s!.Distinct().Count() <= Pravila.MaxKarata)
                .WithMessage($"Možeš kupiti najviše {Pravila.MaxKarata} karata odjednom.");
    }
}

public class KupiKarteCommandHandler : IRequestHandler<KupiKarteCommand, KupovinaDto>
{
    private readonly IMojBasketContext context;
    private readonly IValidator<KupiKarteCommand> validator;
    private readonly IObavestavac obavestavac;
    private readonly TimeProvider time;

    public KupiKarteCommandHandler(IMojBasketContext context, IValidator<KupiKarteCommand> validator,
        IObavestavac obavestavac, TimeProvider time)
    {
        this.context = context;
        this.validator = validator;
        this.obavestavac = obavestavac;
        this.time = time;
    }

    public async Task<KupovinaDto> Handle(KupiKarteCommand request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        if (!await context.Utakmice.AnyAsync(u => u.Id == request.UtakmicaId, cancellationToken))
        {
            throw new NotFoundException($"Utakmica {request.UtakmicaId} ne postoji.");
        }

        var oznake = request.Sjedista!.Distinct().ToArray();
        var sada = time.GetUtcNow().UtcDateTime;

        var moje = await context.Rezervacije
            .Where(r => r.UtakmicaId == request.UtakmicaId && r.KorisnikId == request.KorisnikId
                        && r.Istice > sada && oznake.Contains(r.SjedisteOznaka))
            .ToListAsync(cancellationToken);

        var istekla = oznake.Except(moje.Select(r => r.SjedisteOznaka)).ToArray();
        if (istekla.Length > 0)
        {
            throw new ConflictException($"Rezervacija više ne važi za: {string.Join(", ", istekla)}. Izaberi ponovo.");
        }

        var sjedista = await context.Sjedista
            .Include(s => s.Zona)
            .Where(s => oznake.Contains(s.Oznaka))
            .ToListAsync(cancellationToken);

        var racun = new Racun
        {
            Kod = Guid.NewGuid().ToString("N")[..10].ToUpperInvariant(),
            KorisnikId = request.KorisnikId,
            UtakmicaId = request.UtakmicaId,
            Datum = sada,
            Ukupno = sjedista.Sum(s => s.Zona!.Cena),
        };
        foreach (var oznaka in oznake)
        {
            var sjediste = sjedista.Single(s => s.Oznaka == oznaka);
            racun.Karte.Add(new Karta
            {
                UtakmicaId = request.UtakmicaId,
                SjedisteOznaka = oznaka,
                Cena = sjediste.Zona!.Cena,
            });
        }

        context.Racuni.Add(racun);
        context.Rezervacije.RemoveRange(moje);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictException("Neko od izabranih sedišta je u međuvremenu prodato. Izaberi ponovo.");
        }

        obavestavac.Promenjeno(request.UtakmicaId);
        return new KupovinaDto(racun.Kod, racun.Ukupno);
    }
}
