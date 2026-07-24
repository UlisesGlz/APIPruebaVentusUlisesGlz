using Microsoft.AspNetCore.Identity;
using PruebaVentusUlisesGlz.Application.Interfaces;
using PruebaVentusUlisesGlz.Domain.Entities;

namespace PruebaVentusUlisesGlz.Application.Services;

public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<User> _passwordHasher = new();
    public string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }
    public bool VerifyPassword(User user, string password, string passwordHash)
    {
        var verificationResult = _passwordHasher.VerifyHashedPassword(user, passwordHash, password);
        return verificationResult != PasswordVerificationResult.Failed;
    }
}
