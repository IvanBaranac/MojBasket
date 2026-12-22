namespace Domain;

public class Karta
{
    public int Id { get; set; }

    public string RacunKod { get; set; } = string.Empty;
    public Racun? Racun { get; set; }

    public int UtakmicaId { get; set; }
    public Utakmica? Utakmica { get; set; }

    public string SjedisteOznaka { get; set; } = string.Empty;
    public Sjediste? Sjediste { get; set; }

    public int Cena { get; set; }
}
