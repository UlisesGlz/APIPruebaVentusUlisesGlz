using PruebaVentusUlisesGlz.Application.DTOs;

namespace PruebaVentusUlisesGlz.Application.Interfaces;

public interface IUserAuthService
{
    Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task LogoutAsync(string username, CancellationToken cancellationToken = default);
}
