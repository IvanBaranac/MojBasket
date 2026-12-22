using Application.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MojBasket.Infrastruktura;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        switch (exception)
        {
            case ValidationException v:
                var greske = v.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsJsonAsync(new HttpValidationProblemDetails(greske)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Podaci nisu ispravni.",
                }, ct);
                return true;

            case NotFoundException n:
                await Odgovor(httpContext, StatusCodes.Status404NotFound, "Nije pronađeno.", n.Message, ct);
                return true;

            case ConflictException c:
                await Odgovor(httpContext, StatusCodes.Status409Conflict, "Sukob sa trenutnim stanjem.", c.Message, ct);
                return true;

            case AuthException a:
                await Odgovor(httpContext, StatusCodes.Status401Unauthorized, "Prijava nije uspela.", a.Message, ct);
                return true;

            default:
                return false;
        }
    }

    private static async Task Odgovor(HttpContext http, int status, string naslov, string detalji, CancellationToken ct)
    {
        http.Response.StatusCode = status;
        await http.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Title = naslov, Detail = detalji }, ct);
    }
}
