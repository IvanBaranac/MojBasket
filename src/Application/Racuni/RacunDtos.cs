namespace Application.Racuni;

public record KartaDto(string Sjediste, string Zona, int Cena);

public record RacunDto(
    string Kod, int UtakmicaId, string Domacin, string Gost, string Dvorana, DateTime Pocetak,
    string Kupac, List<KartaDto> Karte, int Ukupno, DateTime Datum);
