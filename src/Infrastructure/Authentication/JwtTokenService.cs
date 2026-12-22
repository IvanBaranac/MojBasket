using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Authentication;

public class JwtTokenService : IJwtService
{
    private readonly JwtOptions options;

    public JwtTokenService(IOptions<JwtOptions> options) => this.options = options.Value;

    public string GenerateToken(string korisnikId, string ime, IEnumerable<string> uloge)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, korisnikId),
            new(ClaimTypes.Name, ime),
        };
        claims.AddRange(uloge.Select(u => new Claim(ClaimTypes.Role, u)));

        var kljuc = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key));
        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(options.TrajanjeMinuta),
            signingCredentials: new SigningCredentials(kljuc, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
