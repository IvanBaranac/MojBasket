using Application.Exceptions;
using FluentValidation;

namespace MojBasket.Infrastruktura;

public static class Poruke
{
    public static bool Poznata(Exception e) => e is ValidationException or NotFoundException or ConflictException;

    public static string Tekst(Exception e) => e switch
    {
        ValidationException v => string.Join(" ", v.Errors.Select(x => x.ErrorMessage).Distinct()),
        _ => e.Message,
    };
}
