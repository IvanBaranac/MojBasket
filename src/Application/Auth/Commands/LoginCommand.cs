using Application.Abstractions;
using Application.Exceptions;
using Domain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Auth.Commands;

public record LoginCommand(string Email, string Lozinka) : IRequest<PrijavaDto>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Email je obavezan.");
        RuleFor(x => x.Lozinka).NotEmpty().WithMessage("Lozinka je obavezna.");
    }
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, PrijavaDto>
{
    private readonly UserManager<Korisnik> userManager;
    private readonly IJwtService jwtService;
    private readonly IValidator<LoginCommand> validator;

    public LoginCommandHandler(UserManager<Korisnik> userManager, IJwtService jwtService, IValidator<LoginCommand> validator)
    {
        this.userManager = userManager;
        this.jwtService = jwtService;
        this.validator = validator;
    }

    public async Task<PrijavaDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var korisnik = await userManager.FindByEmailAsync(request.Email.Trim());
        if (korisnik is null || !await userManager.CheckPasswordAsync(korisnik, request.Lozinka))
        {
            throw new AuthException();
        }

        var uloge = (await userManager.GetRolesAsync(korisnik)).ToArray();
        var token = jwtService.GenerateToken(korisnik.Id, korisnik.PunoIme, uloge);
        return new PrijavaDto(korisnik.Id, korisnik.PunoIme, korisnik.Email!, uloge, token);
    }
}
