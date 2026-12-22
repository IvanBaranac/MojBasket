using Application.Sala.Queries;
using Microsoft.AspNetCore.SignalR;
using MojBasket.Hubs;

namespace MojBasket.Infrastruktura;

public class ObavestavacPosao : BackgroundService
{
    private readonly Obavestavac obavestavac;
    private readonly IHubContext<UtakmicaHub> hub;
    private readonly Posrednik posrednik;
    private readonly ILogger<ObavestavacPosao> log;

    public ObavestavacPosao(Obavestavac obavestavac, IHubContext<UtakmicaHub> hub, Posrednik posrednik,
        ILogger<ObavestavacPosao> log)
    {
        this.obavestavac = obavestavac;
        this.hub = hub;
        this.posrednik = posrednik;
        this.log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        var citac = obavestavac.Citac;
        try
        {
            while (await citac.WaitToReadAsync(stop))
            {
                var utakmice = new HashSet<int>();
                while (citac.TryRead(out var id)) utakmice.Add(id);

                foreach (var id in utakmice)
                {
                    obavestavac.Podigni(id);
                    await PosaljiKlijentima(id, stop);
                }
            }
        }
        catch (OperationCanceledException) { }
    }

    private async Task PosaljiKlijentima(int utakmicaId, CancellationToken stop)
    {
        try
        {
            var nedostupna = await posrednik.Posalji(new GetNedostupnaQuery(utakmicaId), stop);
            await hub.Clients.Group(UtakmicaHub.Grupa(utakmicaId))
                .SendAsync("StanjePromenjeno", new { utakmicaId, nedostupna }, stop);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            log.LogWarning(e, "Obaveštenje za utakmicu {Id} nije poslato.", utakmicaId);
        }
    }
}
