using PruebaVentusUlisesGlz.Application.DTOs;

namespace PruebaVentusUlisesGlz.Application.Interfaces;

public interface IJwtTokenService
{
    TokenResponse CreateToken(TokenRequest request);
}
