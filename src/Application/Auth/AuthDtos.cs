namespace Application.Auth;

public record PrijavaDto(string Id, string Ime, string Email, string[] Uloge, string Token);
