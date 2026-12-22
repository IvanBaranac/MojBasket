namespace Application.Exceptions;

public class AuthException : Exception
{
    public AuthException() : base("Email ili lozinka nisu tačni.") { }
}
