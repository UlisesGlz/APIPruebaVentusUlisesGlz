using Microsoft.Extensions.Options;
using PruebaVentusUlisesGlz.Application.Configuration;
using PruebaVentusUlisesGlz.Application.DTOs;
using PruebaVentusUlisesGlz.Application.Exceptions;
using PruebaVentusUlisesGlz.Application.Interfaces;

namespace PruebaVentusUlisesGlz.Application.Services;

public class JwtTokenService : IJwtTokenService
{
    private const string ClientCredentialsGrantType = "client_credentials";
    private const int UnauthorizedStatusCode = 401;
    private readonly OAuthSettings _oauthSettings;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly JwtSettings _jwtSettings;
    public JwtTokenService(
        IOptions<OAuthSettings> oauthSettings,
        IOptions<JwtSettings> jwtSettings,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _oauthSettings = oauthSettings.Value;
        _jwtSettings = jwtSettings.Value;
        _jwtTokenGenerator = jwtTokenGenerator;
    }
    public TokenResponse CreateToken(TokenRequest request)
    {
        ValidateGrantType(request.GrantType);
        ValidateClientCredentials(request.ClientId, request.ClientSecret);
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);
        var accessToken = _jwtTokenGenerator.GenerateToken(_oauthSettings.ClientId, expiresAt);
        return BuildTokenResponse(accessToken);
    }
    private void ValidateGrantType(string grantType)
    {
        if (!string.Equals(grantType, ClientCredentialsGrantType, StringComparison.Ordinal))
            throw new TaskValidationException("Invalid grant type.", UnauthorizedStatusCode);
    }
    private void ValidateClientCredentials(string clientId, string clientSecret)
    {
        var isValidClientId = string.Equals(clientId, _oauthSettings.ClientId, StringComparison.Ordinal);
        var isValidClientSecret = string.Equals(clientSecret, _oauthSettings.ClientSecret, StringComparison.Ordinal);
        if (!isValidClientId || !isValidClientSecret)
            throw new TaskValidationException("Invalid client credentials.", UnauthorizedStatusCode);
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
