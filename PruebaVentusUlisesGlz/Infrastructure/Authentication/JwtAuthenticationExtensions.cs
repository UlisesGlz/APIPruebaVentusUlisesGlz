using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using PruebaVentusUlisesGlz.Application.Configuration;
using PruebaVentusUlisesGlz.Application.Interfaces;

namespace PruebaVentusUlisesGlz.Infrastructure.Authentication;

public static class JwtAuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        var oauthSettings = EnvironmentSettingsLoader.LoadOAuthSettings();
        var jwtSettings = EnvironmentSettingsLoader.LoadJwtSettings();
        services.Configure<OAuthSettings>(_ => CopyOAuthSettings(oauthSettings, _));
        services.Configure<JwtSettings>(_ => CopyJwtSettings(jwtSettings, _));
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options => ConfigureJwtBearerOptions(options, jwtSettings));
        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });
        return services;
    }
    private static void ConfigureJwtBearerOptions(JwtBearerOptions options, JwtSettings jwtSettings)
    {
        options.TokenValidationParameters = BuildTokenValidationParameters(jwtSettings);
        options.Events = BuildJwtBearerEvents();
    }
    private static TokenValidationParameters BuildTokenValidationParameters(JwtSettings jwtSettings)
    {
        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SigningKey))
        };
    }
    private static JwtBearerEvents BuildJwtBearerEvents()
    {
        return new JwtBearerEvents
        {
            OnTokenValidated = ValidateSessionTokenAsync
        };
    }
    private static async Task ValidateSessionTokenAsync(TokenValidatedContext context)
    {
        var validator = context.HttpContext.RequestServices.GetRequiredService<ISessionTokenValidator>();
        var subject = ReadSubjectClaim(context);
        if (string.IsNullOrWhiteSpace(subject))
        {
            context.Fail("Token subject is missing.");
            return;
        }
        var accessToken = ReadAccessToken(context);
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            context.Fail("Access token is missing.");
            return;
        }
        var isValidSession = await validator.ValidateSessionAsync(subject, accessToken);
        if (!isValidSession)
            context.Fail("Session token is invalid.");
    }
    private static string? ReadSubjectClaim(TokenValidatedContext context)
    {
        var subjectClaim = context.Principal?.FindFirst(JwtRegisteredClaimNames.Sub);
        if (subjectClaim is not null)
            return subjectClaim.Value;
        return context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
    private static string ReadAccessToken(TokenValidatedContext context)
    {
        var authorizationHeader = context.HttpContext.Request.Headers.Authorization.ToString();
        const string bearerPrefix = "Bearer ";
        if (!authorizationHeader.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase))
            return string.Empty;
        return authorizationHeader[bearerPrefix.Length..].Trim();
    }
    private static void CopyOAuthSettings(OAuthSettings source, OAuthSettings target)
    {
        target.ClientId = source.ClientId;
        target.ClientSecret = source.ClientSecret;
        target.Jwt = source.Jwt;
    }
    private static void CopyJwtSettings(JwtSettings source, JwtSettings target)
    {
        target.Issuer = source.Issuer;
        target.Audience = source.Audience;
        target.SigningKey = source.SigningKey;
        target.ExpirationMinutes = source.ExpirationMinutes;
    }
}
