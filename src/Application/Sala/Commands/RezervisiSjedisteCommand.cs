using Application.Abstractions;
using Application.Exceptions;
using Domain;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Sala.Commands;

public record RezervisiSjedisteCommand(int UtakmicaId, string KorisnikId, string Oznaka) : IRequest;

public class RezervisiSjedisteCommandValidator : AbstractValidator<RezervisiSjedisteCommand>
{
    public RezervisiSjedisteCommandValidator()
    {
        RuleFor(x => x.UtakmicaId).GreaterThan(0).WithMessage("Utakmica nije izabrana.");
        RuleFor(x => x.KorisnikId).NotEmpty().WithMessage("Korisnik nije poznat.");
        RuleFor(x => x.Oznaka).NotEmpty().WithMessage("Sedište nije izabrano.");
    }
}

public class RezervisiSjedisteCommandHandler : IRequestHandler<RezervisiSjedisteCommand>
{
    private readonly IMojBasketContext context;
    private readonly IValidator<RezervisiSjedisteCommand> validator;
    private readonly IObavestavac obavestavac;
    private readonly TimeProvider time;

    public RezervisiSjedisteCommandHandler(IMojBasketContext context, IValidator<RezervisiSjedisteCommand> validator,
        IObavestavac obavestavac, TimeProvider time)
    {
        this.context = context;
        this.validator = validator;
        this.obavestavac = obavestavac;
        this.time = time;
    }

    public async Task Handle(RezervisiSjedisteCommand request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        if (!await context.Utakmice.AnyAsync(u => u.Id == request.UtakmicaId, cancellationToken))
        {
            throw new NotFoundException($"Utakmica {request.UtakmicaId} ne postoji.");
        }
        if (!await context.Sjedista.AnyAsync(s => s.Oznaka == request.Oznaka, cancellationToken))
        {
            throw new NotFoundException($"Sedište {request.Oznaka} ne postoji.");
        }

        var sada = time.GetUtcNow().UtcDateTime;

        await context.Rezervacije
            .Where(r => r.UtakmicaId == request.UtakmicaId && r.SjedisteOznaka == request.Oznaka && r.Istice <= sada)
            .ExecuteDeleteAsync(cancellationToken);

        if (await context.Karte.AnyAsync(k => k.UtakmicaId == request.UtakmicaId && k.SjedisteOznaka == request.Oznaka, cancellationToken))
        {
            throw new ConflictException($"Sedište {request.Oznaka} je prodato.");
        }

        var drzalac = await context.Rezervacije
            .Where(r => r.UtakmicaId == request.UtakmicaId && r.SjedisteOznaka == request.Oznaka)
            .Select(r => r.KorisnikId)
            .FirstOrDefaultAsync(cancellationToken);
        if (drzalac is not null)
        {
            if (drzalac == request.KorisnikId) return;
            throw new ConflictException($"Sedište {request.Oznaka} je trenutno izabrao drugi kupac.");
        }

        var vecIzabrano = await context.Rezervacije
            .CountAsync(r => r.UtakmicaId == request.UtakmicaId && r.KorisnikId == request.KorisnikId && r.Istice > sada, cancellationToken);
        if (vecIzabrano >= Pravila.MaxKarata)
        {
            throw new ConflictException($"Možeš izabrati najviše {Pravila.MaxKarata} sedišta.");
        }

        context.Rezervacije.Add(new Rezervacija
        {
            UtakmicaId = request.UtakmicaId,
            SjedisteOznaka = request.Oznaka,
            KorisnikId = request.KorisnikId,
            Istice = sada + Pravila.TrajanjeRezervacije,
        });

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictException($"Sedište {request.Oznaka} je trenutno izabrao drugi kupac.");
        }

        obavestavac.Promenjeno(request.UtakmicaId);
    }
}
