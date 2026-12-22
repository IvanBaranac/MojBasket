using Application.Abstractions;
using Application.Exceptions;
using Domain;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Utakmice.Commands;

public record UpdateUtakmicaCommand(
    int Id,
    string Domacin,
    string Gost,
    string Dvorana,
    DateTime Pocetak,
    string TakmicenjeKod,
    List<int>? TagIds = null,
    List<AtributVrednost>? Atributi = null) : IRequest, IUtakmicaPodaci;

public class UpdateUtakmicaValidator : UtakmicaPodaciValidator<UpdateUtakmicaCommand>
{
}

public class UpdateUtakmicaCommandHandler : IRequestHandler<UpdateUtakmicaCommand>
{
    private readonly IMojBasketContext context;
    private readonly IValidator<UpdateUtakmicaCommand> validator;
    private readonly TimeProvider time;

    public UpdateUtakmicaCommandHandler(IMojBasketContext context, IValidator<UpdateUtakmicaCommand> validator, TimeProvider time)
    {
        this.context = context;
        this.validator = validator;
        this.time = time;
    }

    public async Task Handle(UpdateUtakmicaCommand request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var utakmica = await context.Utakmice
            .Include(u => u.Tagovi)
            .Include(u => u.UtakmicaAtributi).ThenInclude(x => x.Atribut)
            .SingleOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
        if (utakmica is null)
        {
            throw new NotFoundException($"Utakmica {request.Id} ne postoji.");
        }

        if (request.Pocetak != utakmica.Pocetak && request.Pocetak <= Vreme.LokalnoSada(time))
        {
            throw new ValidationException([new ValidationFailure(nameof(request.Pocetak), "Početak utakmice mora biti u budućnosti.")]);
        }

        if (!await context.Takmicenja.AnyAsync(t => t.Kod == request.TakmicenjeKod, cancellationToken))
        {
            throw new ValidationException([new ValidationFailure(nameof(request.TakmicenjeKod),
                $"Takmičenje '{request.TakmicenjeKod}' ne postoji.")]);
        }

        var dvorana = request.Dvorana.Trim();
        if (await context.Utakmice.AnyAsync(u => u.Id != request.Id && u.Dvorana == dvorana && u.Pocetak == request.Pocetak, cancellationToken))
        {
            throw new ConflictException($"U hali '{dvorana}' u to vreme već postoji utakmica.");
        }

        utakmica.Domacin = request.Domacin.Trim();
        utakmica.Gost = request.Gost.Trim();
        utakmica.Dvorana = dvorana;
        utakmica.Pocetak = request.Pocetak;
        utakmica.TakmicenjeKod = request.TakmicenjeKod;

        var tagIds = request.TagIds ?? [];
        var tagovi = await context.Tagovi.Where(t => tagIds.Contains(t.Id)).ToListAsync(cancellationToken);
        if (tagovi.Count != tagIds.Count)
        {
            throw new ValidationException([new ValidationFailure(nameof(request.TagIds), "Neki od izabranih tagova ne postoji.")]);
        }
        utakmica.Tagovi.RemoveAll(t => !tagIds.Contains(t.Id));
        foreach (var tag in tagovi.Where(t => utakmica.Tagovi.All(x => x.Id != t.Id)))
        {
            utakmica.Tagovi.Add(tag);
        }

        var trazeni = (request.Atributi ?? [])
            .Select(a => (Naziv: a.Naziv.Trim(), Vrednost: a.Vrednost.Trim()))
            .ToList();
        var trazeniNazivi = trazeni.Select(a => a.Naziv).ToList();

        foreach (var uklonjen in utakmica.UtakmicaAtributi.Where(x => !trazeniNazivi.Contains(x.Atribut!.Naziv)).ToList())
        {
            context.UtakmicaAtributi.Remove(uklonjen);
        }

        var poznati = await context.Atributi.Where(a => trazeniNazivi.Contains(a.Naziv)).ToListAsync(cancellationToken);
        foreach (var (naziv, vrednost) in trazeni)
        {
            var postojeci = utakmica.UtakmicaAtributi.FirstOrDefault(x => x.Atribut!.Naziv == naziv);
            if (postojeci is not null)
            {
                postojeci.Vrednost = vrednost;
            }
            else
            {
                var atribut = poznati.SingleOrDefault(a => a.Naziv == naziv) ?? new Atribut { Naziv = naziv };
                utakmica.UtakmicaAtributi.Add(new UtakmicaAtribut { Atribut = atribut, Vrednost = vrednost });
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
