namespace Domain;

public class UtakmicaAtribut
{
    public int UtakmicaId { get; set; }
    public Utakmica? Utakmica { get; set; }

    public int AtributId { get; set; }
    public Atribut? Atribut { get; set; }

    public string Vrednost { get; set; } = string.Empty;
}
