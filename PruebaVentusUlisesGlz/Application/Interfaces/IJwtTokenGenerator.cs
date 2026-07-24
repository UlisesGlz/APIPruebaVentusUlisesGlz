namespace PruebaVentusUlisesGlz.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(string subject, DateTime expiresAt);
    int GetExpirationSeconds();
}
