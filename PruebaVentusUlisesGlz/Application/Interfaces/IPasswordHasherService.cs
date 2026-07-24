using PruebaVentusUlisesGlz.Domain.Entities;

namespace PruebaVentusUlisesGlz.Application.Interfaces;

public interface IPasswordHasherService
{
    string HashPassword(User user, string password);
    bool VerifyPassword(User user, string password, string passwordHash);
}
