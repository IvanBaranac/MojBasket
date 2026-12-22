using Application.Tagovi;

namespace Application.Utakmice;

public record UtakmicaListItemDto(
    int Id, string Domacin, string Gost, string Dvorana, DateTime Pocetak,
    string Takmicenje, List<string> Tagovi, int Slobodno, int Ukupno);

public record AtributDto(string Naziv, string Vrednost);

public record UtakmicaDetaljiDto(
    int Id, string Domacin, string Gost, string Dvorana, DateTime Pocetak,
    string TakmicenjeKod, string Takmicenje,
    List<TagDto> Tagovi, List<AtributDto> Atributi,
    int Slobodno, int Ukupno);

public record SlobodnoDto(int Id, int Slobodno);

public record AtributVrednost(string Naziv, string Vrednost);
