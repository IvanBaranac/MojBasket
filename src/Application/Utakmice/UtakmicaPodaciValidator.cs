using FluentValidation;

namespace Application.Utakmice;

public interface IUtakmicaPodaci
{
    string Domacin { get; }
    string Gost { get; }
    string Dvorana { get; }
    DateTime Pocetak { get; }
    string TakmicenjeKod { get; }
    List<int>? TagIds { get; }
    List<AtributVrednost>? Atributi { get; }
}

public abstract class UtakmicaPodaciValidator<T> : AbstractValidator<T> where T : IUtakmicaPodaci
{
    protected UtakmicaPodaciValidator()
    {
        RuleFor(x => x.Domacin)
            .NotEmpty().WithMessage("Domaćin je obavezan.")
            .MaximumLength(100).WithMessage("Naziv domaćina može imati najviše 100 znakova.");

        RuleFor(x => x.Gost)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Gost je obavezan.")
            .MaximumLength(100).WithMessage("Naziv gosta može imati najviše 100 znakova.")
            .Must((x, gost) => !string.Equals(gost.Trim(), x.Domacin?.Trim(), StringComparison.OrdinalIgnoreCase))
            .WithMessage("Domaćin i gost ne mogu biti isti tim.");

        RuleFor(x => x.Dvorana)
            .NotEmpty().WithMessage("Hala je obavezna.")
            .MaximumLength(100).WithMessage("Naziv hale može imati najviše 100 znakova.");

        RuleFor(x => x.TakmicenjeKod)
            .NotEmpty().WithMessage("Takmičenje je obavezno.");

        RuleFor(x => x.TagIds)
            .Must(t => t!.Distinct().Count() == t!.Count).WithMessage("Tagovi moraju biti različiti.")
            .When(x => x.TagIds is not null);

        RuleFor(x => x.Atributi)
            .Cascade(CascadeMode.Stop)
            .Must(a => a!.All(p => !string.IsNullOrWhiteSpace(p.Naziv) && p.Naziv.Trim().Length <= 50))
                .WithMessage("Naziv atributa je obavezan i može imati najviše 50 znakova.")
            .Must(a => a!.All(p => !string.IsNullOrWhiteSpace(p.Vrednost) && p.Vrednost.Trim().Length <= 200))
                .WithMessage("Vrednost atributa je obavezna i može imati najviše 200 znakova.")
            .Must(a => a!.Select(p => p.Naziv.Trim().ToLowerInvariant()).Distinct().Count() == a!.Count)
                .WithMessage("Atributi moraju biti različiti.")
            .When(x => x.Atributi is not null);
    }
}
