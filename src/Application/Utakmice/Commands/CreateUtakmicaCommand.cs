using Application.Abstractions;
using Application.Exceptions;
using Domain;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Utakmice.Commands;

public record CreateUtakmicaCommand(
    string Domacin,
    string Gost,
    string Dvorana,
    DateTime Pocetak,
    string TakmicenjeKod,
    List<int>? TagIds = null,
    List<AtributVrednost>? Atributi = null) : IRequest<int>, IUtakmicaPodaci;

public class CreateUtakmicaValidator : UtakmicaPodaciValidator<CreateUtakmicaCommand>
{
    public CreateUtakmicaValidator(TimeProvider time)
    {
        RuleFor(x => x.Pocetak)
            .Must(p => p > Vreme.LokalnoSada(time)).WithMessage("Početak utakmice mora biti u budućnosti.");
    }
}

public class CreateUtakmicaCommandHandler : IRequestHandler<CreateUtakmicaCommand, int>
{
    private readonly IMojBasketContext context;
    private readonly IValidator<CreateUtakmicaCommand> validator;

    public CreateUtakmicaCommandHandler(IMojBasketContext context, IValidator<CreateUtakmicaCommand> validator)
    {
        this.context = context;
        this.validator = validator;
    }

    public async Task<int> Handle(CreateUtakmicaCommand request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var dvorana = request.Dvorana.Trim();

        if (!await context.Takmicenja.AnyAsync(t => t.Kod == request.TakmicenjeKod, cancellationToken))
        {
            throw new ValidationException([new ValidationFailure(nameof(request.TakmicenjeKod),
                $"Takmičenje '{request.TakmicenjeKod}' ne postoji.")]);
        }

        if (await context.Utakmice.AnyAsync(u => u.Dvorana == dvorana && u.Pocetak == request.Pocetak, cancellationToken))
        {
            throw new ConflictException($"U hali '{dvorana}' u to vreme već postoji utakmica.");
        }

        var utakmica = new Utakmica
        {
            Domacin = request.Domacin.Trim(),
            Gost = request.Gost.Trim(),
            Dvorana = dvorana,
            Pocetak = request.Pocetak,
            TakmicenjeKod = request.TakmicenjeKod,
        };

        var tagIds = request.TagIds ?? [];
        if (tagIds.Count > 0)
        {
            var tagovi = await context.Tagovi.Where(t => tagIds.Contains(t.Id)).ToListAsync(cancellationToken);
            if (tagovi.Count != tagIds.Count)
            {
                throw new ValidationException([new ValidationFailure(nameof(request.TagIds), "Neki od izabranih tagova ne postoji.")]);
            }
            utakmica.Tagovi.AddRange(tagovi);
        }

        foreach (var a in request.Atributi ?? [])
        {
            var naziv = a.Naziv.Trim();
            var atribut = await context.Atributi.SingleOrDefaultAsync(x => x.Naziv == naziv, cancellationToken)
                          ?? new Atribut { Naziv = naziv };
            utakmica.UtakmicaAtributi.Add(new UtakmicaAtribut { Atribut = atribut, Vrednost = a.Vrednost.Trim() });
        }

        context.Utakmice.Add(utakmica);
        await context.SaveChangesAsync(cancellationToken);
        return utakmica.Id;
    }
}
