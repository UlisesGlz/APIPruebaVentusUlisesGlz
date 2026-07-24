using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PruebaVentusUlisesGlz.Application.Configuration;
using PruebaVentusUlisesGlz.Application.DTOs;
using PruebaVentusUlisesGlz.Application.Exceptions;
using PruebaVentusUlisesGlz.Application.Interfaces;
using PruebaVentusUlisesGlz.Domain.Entities;
using PruebaVentusUlisesGlz.Infrastructure.Data;

namespace PruebaVentusUlisesGlz.Application.Services;

public class UserAuthService : IUserAuthService
{
    private const int UnauthorizedStatusCode = 401;
    private readonly TaskDbContext _context;
    private readonly IPasswordHasherService _passwordHasherService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly JwtSettings _jwtSettings;
    public UserAuthService(
        TaskDbContext context,
        IPasswordHasherService passwordHasherService,
        IJwtTokenGenerator jwtTokenGenerator,
        IOptions<JwtSettings> jwtSettings)
    {
        _context = context;
        _passwordHasherService = passwordHasherService;
        _jwtTokenGenerator = jwtTokenGenerator;
        _jwtSettings = jwtSettings.Value;
    }
    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await FindUserByUsernameAsync(request.Username, cancellationToken);
        ValidateCredentials(user, request.Password);
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);
        var accessToken = _jwtTokenGenerator.GenerateToken(user!.Username, expiresAt);
        await PersistSessionTokenAsync(user, accessToken, cancellationToken);
        return BuildTokenResponse(accessToken);
    }
    public async System.Threading.Tasks.Task LogoutAsync(string username, CancellationToken cancellationToken = default)
    {
        var user = await FindUserByUsernameAsync(username, cancellationToken);
        if (user is null)
            throw new TaskValidationException("User session was not found.", UnauthorizedStatusCode);
        user.Token = null;
        await _context.SaveChangesAsync(cancellationToken);
    }
    private async Task<User?> FindUserByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        return await _context.Users.FirstOrDefaultAsync(
            user => user.Username == username,
            cancellationToken);
    }
    private void ValidateCredentials(User? user, string password)
    {
        if (user is null)
            throw new TaskValidationException("Invalid username or password.", UnauthorizedStatusCode);
        var isValidPassword = _passwordHasherService.VerifyPassword(user, password, user.PasswordHash);
        if (!isValidPassword)
            throw new TaskValidationException("Invalid username or password.", UnauthorizedStatusCode);
    }
    private async System.Threading.Tasks.Task PersistSessionTokenAsync(User user, string accessToken, CancellationToken cancellationToken)
    {
        user.Token = accessToken;
        await _context.SaveChangesAsync(cancellationToken);
    }
    private TokenResponse BuildTokenResponse(string accessToken)
    {
        return new TokenResponse
        {
            AccessToken = accessToken,
            TokenType = "Bearer",
            ExpiresIn = _jwtTokenGenerator.GetExpirationSeconds()
        };
    }
}
