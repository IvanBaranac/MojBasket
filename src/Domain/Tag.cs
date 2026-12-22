namespace Domain;

public class Tag
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;

    public List<Utakmica> Utakmice { get; set; } = [];
}
