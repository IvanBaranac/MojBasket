using Application.Racuni;

namespace Application.Abstractions;

public interface IRacunPdfGenerator
{
    byte[] Napravi(RacunDto racun);
}
