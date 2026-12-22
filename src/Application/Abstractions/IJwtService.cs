namespace Application.Abstractions;

public interface IJwtService
{
    string GenerateToken(string korisnikId, string ime, IEnumerable<string> uloge);
}
