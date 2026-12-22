namespace Domain;

public class Atribut
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;

    public List<UtakmicaAtribut> UtakmicaAtributi { get; set; } = [];
}
