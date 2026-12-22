namespace Domain;

public class Utakmica
{
    public int Id { get; set; }
    public string Domacin { get; set; } = string.Empty;
    public string Gost { get; set; } = string.Empty;
    public string Dvorana { get; set; } = string.Empty;
    public DateTime Pocetak { get; set; }

    public string TakmicenjeKod { get; set; } = string.Empty;
    public Takmicenje? Takmicenje { get; set; }

    public List<Tag> Tagovi { get; set; } = [];

    public List<UtakmicaAtribut> UtakmicaAtributi { get; set; } = [];

    public List<Rezervacija> Rezervacije { get; set; } = [];
    public List<Karta> Karte { get; set; } = [];
}
