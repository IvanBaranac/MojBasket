namespace Application.Sala;

public record SjedisteDto(string Oznaka, char Red, int Broj, string ZonaKod, string Zona, int Cena);

public record RezervisanoSjedisteDto(string Oznaka, string KorisnikId, DateTime Istice);

public record StanjeSaleDto(string[] Prodana, List<RezervisanoSjedisteDto> Rezervisana);

public record KupovinaDto(string Kod, int Ukupno);
