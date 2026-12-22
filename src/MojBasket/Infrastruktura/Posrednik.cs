using MediatR;

namespace MojBasket.Infrastruktura;

public class Posrednik
{
    private readonly IServiceScopeFactory fabrika;

    public Posrednik(IServiceScopeFactory fabrika) => this.fabrika = fabrika;

    public async Task<T> Posalji<T>(IRequest<T> zahtev, CancellationToken ct = default)
    {
        using var scope = fabrika.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ISender>().Send(zahtev, ct);
    }

    public async Task Posalji(IRequest zahtev, CancellationToken ct = default)
    {
        using var scope = fabrika.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ISender>().Send(zahtev, ct);
    }
}
