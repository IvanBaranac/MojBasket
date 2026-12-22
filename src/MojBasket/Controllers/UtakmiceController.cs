using Application.Sala;
using Application.Sala.Commands;
using Application.Sala.Queries;
using Application.Utakmice;
using Application.Utakmice.Commands;
using Application.Utakmice.Queries;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MojBasket.Infrastruktura;

namespace MojBasket.Controllers;

[ApiController]
[Route("api/utakmice/v1")]
[Authorize]
public class UtakmiceController : ControllerBase
{
    private readonly ISender sender;

    public UtakmiceController(ISender sender) => this.sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<UtakmicaListItemDto>>> Pretraga(
        [FromQuery] string? tim, [FromQuery] string? takmicenje, [FromQuery] string? tag, [FromQuery] bool samoSlobodne = false) =>
        Ok(await sender.Send(new SearchUtakmiceQuery(tim, takmicenje, tag, samoSlobodne)));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UtakmicaDetaljiDto>> Jedna(int id) =>
        Ok(await sender.Send(new GetUtakmicaQuery(id)));

    [HttpGet("slobodno")]
    public async Task<ActionResult<List<SlobodnoDto>>> Slobodno() =>
        Ok(await sender.Send(new GetSlobodnoQuery()));

    [HttpGet("{id:int}/slobodna-mesta")]
    public async Task<ActionResult<string[]>> SlobodnaMesta(int id) =>
        Ok(await sender.Send(new GetSlobodnaSjedistaQuery(id)));

    [HttpGet("{id:int}/sala")]
    public async Task<ActionResult<StanjeSaleDto>> Sala(int id) =>
        Ok(await sender.Send(new GetStanjeSaleQuery(id)));

    [HttpPost("{id:int}/rezervacije/{oznaka}")]
    public async Task<IActionResult> Rezervisi(int id, string oznaka)
    {
        await sender.Send(new RezervisiSjedisteCommand(id, User.IdKorisnika(), oznaka));
        return NoContent();
    }

    [HttpDelete("{id:int}/rezervacije/{oznaka}")]
    public async Task<IActionResult> Otkazi(int id, string oznaka)
    {
        await sender.Send(new OtkaziRezervacijuCommand(id, User.IdKorisnika(), oznaka));
        return NoContent();
    }

    [HttpPost("{id:int}/kupi")]
    public async Task<ActionResult<KupovinaDto>> Kupi(int id, KupovinaZahtev zahtev)
    {
        var korisnik = User.IdKorisnika();
        var rezervisana = new List<string>();
        try
        {
            foreach (var oznaka in zahtev.Sjedista ?? [])
            {
                await sender.Send(new RezervisiSjedisteCommand(id, korisnik, oznaka));
                rezervisana.Add(oznaka);
            }
            return Ok(await sender.Send(new KupiKarteCommand(id, korisnik, zahtev.Sjedista)));
        }
        catch
        {
            foreach (var oznaka in rezervisana)
                await sender.Send(new OtkaziRezervacijuCommand(id, korisnik, oznaka));
            throw;
        }
    }

    [HttpPost]
    [Authorize(Roles = Uloge.Admin)]
    public async Task<IActionResult> Kreiraj(CreateUtakmicaCommand komanda)
    {
        var id = await sender.Send(komanda);
        return CreatedAtAction(nameof(Jedna), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Uloge.Admin)]
    public async Task<IActionResult> Izmeni(int id, UtakmicaZahtev zahtev)
    {
        await sender.Send(new UpdateUtakmicaCommand(id, zahtev.Domacin, zahtev.Gost, zahtev.Dvorana,
            zahtev.Pocetak, zahtev.TakmicenjeKod, zahtev.TagIds, zahtev.Atributi));
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Uloge.Admin)]
    public async Task<IActionResult> Obrisi(int id)
    {
        await sender.Send(new DeleteUtakmicaCommand(id));
        return NoContent();
    }
}

public record KupovinaZahtev(string[]? Sjedista);

public record UtakmicaZahtev(
    string Domacin, string Gost, string Dvorana, DateTime Pocetak, string TakmicenjeKod,
    List<int>? TagIds = null, List<AtributVrednost>? Atributi = null);
