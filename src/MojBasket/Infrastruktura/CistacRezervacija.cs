using Application.Sala.Commands;

namespace MojBasket.Infrastruktura;

public class CistacRezervacija : BackgroundService
{
    private readonly Posrednik posrednik;
    private readonly ILogger<CistacRezervacija> log;

    public CistacRezervacija(Posrednik posrednik, ILogger<CistacRezervacija> log)
    {
        this.posrednik = posrednik;
        this.log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var sat = new PeriodicTimer(TimeSpan.FromSeconds(1));
        try
        {
            while (await sat.WaitForNextTickAsync(stop))
            {
                try { await posrednik.Posalji(new OcistiIstekleRezervacijeCommand(), stop); }
                catch (Exception e) when (e is not OperationCanceledException)
                {
                    log.LogWarning(e, "Čišćenje isteklih rezervacija nije uspelo.");
                }
            }
        }
        catch (OperationCanceledException) { }
    }
}
