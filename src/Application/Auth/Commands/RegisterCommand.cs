using Domain;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Auth.Commands;

public record RegisterCommand(string Email, string Lozinka, string Ime, string Prezime) : IRequest;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email je obavezan.")
            .EmailAddress().WithMessage("Email nije u ispravnom obliku.")
            .MaximumLength(100).WithMessage("Email može imati najviše 100 znakova.");
        RuleFor(x => x.Ime)
            .NotEmpty().WithMessage("Ime je obavezno.")
            .MaximumLength(50).WithMessage("Ime može imati najviše 50 znakova.");
        RuleFor(x => x.Prezime)
            .NotEmpty().WithMessage("Prezime je obavezno.")
            .MaximumLength(50).WithMessage("Prezime može imati najviše 50 znakova.");
        RuleFor(x => x.Lozinka)
            .NotEmpty().WithMessage("Lozinka je obavezna.");
    }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand>
{
    private readonly UserManager<Korisnik> userManager;
    private readonly IValidator<RegisterCommand> validator;

    public RegisterCommandHandler(UserManager<Korisnik> userManager, IValidator<RegisterCommand> validator)
    {
        this.userManager = userManager;
        this.validator = validator;
    }

    public async Task Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var email = request.Email.Trim();
        var korisnik = new Korisnik
        {
            UserName = email,
            Email = email,
            Ime = request.Ime.Trim(),
            Prezime = request.Prezime.Trim(),
        };

        var rezultat = await userManager.CreateAsync(korisnik, request.Lozinka);
        if (!rezultat.Succeeded)
        {
            throw new ValidationException(rezultat.Errors.Select(e =>
                new ValidationFailure(NazivPolja(e.Code), e.Description)));
        }

        await userManager.AddToRoleAsync(korisnik, Uloge.Korisnik);
    }

    private static string NazivPolja(string kodGreske) => kodGreske switch
    {
        var k when k.StartsWith("Password", StringComparison.Ordinal) => nameof(RegisterCommand.Lozinka),
        var k when k.Contains("Email", StringComparison.Ordinal) || k.Contains("UserName", StringComparison.Ordinal)
            => nameof(RegisterCommand.Email),
        _ => string.Empty,
    };
}
