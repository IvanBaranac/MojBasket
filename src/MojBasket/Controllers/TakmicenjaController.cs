using Application.Takmicenja;
using Application.Takmicenja.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MojBasket.Controllers;

[ApiController]
[Route("api/takmicenja")]
[Authorize]
public class TakmicenjaController : ControllerBase
{
    private readonly ISender sender;

    public TakmicenjaController(ISender sender) => this.sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<TakmicenjeDto>>> Sva() =>
        Ok(await sender.Send(new GetTakmicenjaQuery()));

    [HttpGet("{kod}/utakmice")]
    public async Task<ActionResult<TakmicenjeUtakmiceDto>> Utakmice(string kod) =>
        Ok(await sender.Send(new GetTakmicenjeUtakmiceQuery(kod)));
}
