using System.Threading.Channels;
using Application.Abstractions;

namespace MojBasket.Infrastruktura;

public class Obavestavac : IObavestavac
{
    private readonly Channel<int> red = Channel.CreateUnbounded<int>(new UnboundedChannelOptions { SingleReader = true });

    public event Action<int>? Promenjena;

    public ChannelReader<int> Citac => red.Reader;

    public void Promenjeno(int utakmicaId) => red.Writer.TryWrite(utakmicaId);

    public void Podigni(int utakmicaId) => Promenjena?.Invoke(utakmicaId);
}
