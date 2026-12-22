using System.Security.Claims;

namespace MojBasket.Infrastruktura;

public static class ClaimsExtensions
{
    public static string IdKorisnika(this ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new Application.Exceptions.AuthException();
}
