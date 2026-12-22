namespace Domain;

public class Takmicenje
{
    public string Kod { get; set; } = string.Empty;
    public string Naziv { get; set; } = string.Empty;

    public List<Utakmica> Utakmice { get; set; } = [];
}
