using Application.Auth;
using Application.Auth.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MojBasket.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly ISender sender;

    public AuthController(ISender sender) => this.sender = sender;

    [HttpPost("login")]
    public async Task<ActionResult<PrijavaDto>> Login(LoginCommand komanda) =>
        Ok(await sender.Send(komanda));

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterCommand komanda)
    {
        await sender.Send(komanda);
        return StatusCode(StatusCodes.Status201Created);
    }
}
