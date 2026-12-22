namespace Application.Takmicenja;

public record TakmicenjeDto(string Kod, string Naziv);

public record TakmicenjeUtakmiceDto(string Kod, string Naziv, List<TakmicenjeUtakmicaItemDto> Utakmice);

public record TakmicenjeUtakmicaItemDto(int Id, string Domacin, string Gost, DateTime Pocetak);
