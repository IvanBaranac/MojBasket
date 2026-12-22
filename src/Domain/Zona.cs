namespace Domain;

public class Zona
{
    public string Kod { get; set; } = string.Empty;
    public string Naziv { get; set; } = string.Empty;

    public int Cena { get; set; }

    public List<Sjediste> Sjedista { get; set; } = [];
}
