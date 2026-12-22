using Application.Sala.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MojBasket.Hubs;

[Authorize]
public class UtakmicaHub : Hub
{
    private readonly ISender sender;

    public UtakmicaHub(ISender sender) => this.sender = sender;

    public static string Grupa(int id) => $"utakmica-{id}";

    public async Task<string[]> Prati(int utakmicaId)
    {
        string[] nedostupna;
        try
        {
            nedostupna = await sender.Send(new GetNedostupnaQuery(utakmicaId));
        }
        catch (Application.Exceptions.NotFoundException)
        {
            throw new HubException("Utakmica ne postoji.");
        }
        await Groups.AddToGroupAsync(Context.ConnectionId, Grupa(utakmicaId));
        return nedostupna;
    }

    public Task PrestaniPratiti(int utakmicaId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, Grupa(utakmicaId));
}
