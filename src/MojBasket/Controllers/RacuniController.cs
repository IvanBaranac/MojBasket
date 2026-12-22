using Application.Racuni;
using Application.Racuni.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MojBasket.Infrastruktura;

namespace MojBasket.Controllers;

[ApiController]
[Route("api/racuni/v1")]
[Authorize]
public class RacuniController : ControllerBase
{
    private readonly ISender sender;

    public RacuniController(ISender sender) => this.sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<RacunDto>>> Moji() =>
        Ok(await sender.Send(new GetMojiRacuniQuery(User.IdKorisnika())));

    [HttpGet("{kod}/pdf")]
    public async Task<IActionResult> Pdf(string kod) =>
        File(await sender.Send(new GetRacunPdfQuery(kod, User.IdKorisnika())), "application/pdf");
}
