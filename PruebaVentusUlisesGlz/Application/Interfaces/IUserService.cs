using PruebaVentusUlisesGlz.Application.DTOs;

namespace PruebaVentusUlisesGlz.Application.Interfaces;

public interface IUserService
{
    Task<UserDto> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
}
