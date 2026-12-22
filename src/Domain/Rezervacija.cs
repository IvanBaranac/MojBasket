namespace Domain;

public class Rezervacija
{
    public int Id { get; set; }

    public int UtakmicaId { get; set; }
    public Utakmica? Utakmica { get; set; }

    public string SjedisteOznaka { get; set; } = string.Empty;
    public Sjediste? Sjediste { get; set; }

    public string KorisnikId { get; set; } = string.Empty;
    public Korisnik? Korisnik { get; set; }

    public DateTime Istice { get; set; }
}
