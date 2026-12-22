using Application.Tagovi;
using Application.Tagovi.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MojBasket.Controllers;

[ApiController]
[Route("api/tagovi")]
[Authorize]
public class TagoviController : ControllerBase
{
    private readonly ISender sender;

    public TagoviController(ISender sender) => this.sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<TagDto>>> Svi() => Ok(await sender.Send(new GetTagoviQuery()));
}
