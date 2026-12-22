namespace Domain;

public class Sjediste
{
    public string Oznaka { get; set; } = string.Empty;
    public char Red { get; set; }
    public int Broj { get; set; }

    public string ZonaKod { get; set; } = string.Empty;
    public Zona? Zona { get; set; }
}
