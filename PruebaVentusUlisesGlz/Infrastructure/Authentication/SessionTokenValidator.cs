using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PruebaVentusUlisesGlz.Application.Configuration;
using PruebaVentusUlisesGlz.Application.Interfaces;
using PruebaVentusUlisesGlz.Infrastructure.Data;

namespace PruebaVentusUlisesGlz.Infrastructure.Authentication;

public class SessionTokenValidator : ISessionTokenValidator
{
    private readonly TaskDbContext _context;
    private readonly OAuthSettings _oauthSettings;
    public SessionTokenValidator(TaskDbContext context, IOptions<OAuthSettings> oauthSettings)
    {
        _context = context;
        _oauthSettings = oauthSettings.Value;
    }
    public async Task<bool> ValidateSessionAsync(string subject, string accessToken, CancellationToken cancellationToken = default)
    {
        var user = await FindUserByUsernameAsync(subject, cancellationToken);
        if (user is not null)
            return string.Equals(user.Token, accessToken, StringComparison.Ordinal);
        return IsOAuthClientSubject(subject);
    }
    private Task<Domain.Entities.User?> FindUserByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        return _context.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Username == username, cancellationToken);
    }
    private bool IsOAuthClientSubject(string subject)
    {
        return string.Equals(subject, _oauthSettings.ClientId, StringComparison.Ordinal);
    }
}
