namespace Infrastructure.Authentication;

public class JwtOptions
{
    public const string Sekcija = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "MojBasket";
    public string Audience { get; set; } = "MojBasket.Klijenti";
    public int TrajanjeMinuta { get; set; } = 60;
}
