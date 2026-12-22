namespace Domain;

public class Racun
{
    public string Kod { get; set; } = string.Empty;

    public string KorisnikId { get; set; } = string.Empty;
    public Korisnik? Korisnik { get; set; }

    public int UtakmicaId { get; set; }
    public Utakmica? Utakmica { get; set; }

    public int Ukupno { get; set; }

    public DateTime Datum { get; set; }

    public List<Karta> Karte { get; set; } = [];
}
