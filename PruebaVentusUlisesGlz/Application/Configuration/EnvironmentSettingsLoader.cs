using PruebaVentusUlisesGlz.Application.Configuration;

namespace PruebaVentusUlisesGlz.Application.Configuration;

public static class EnvironmentSettingsLoader
{
    public static string LoadConnectionString()
    {
        return LoadRequiredValue("DATABASE_CONNECTION_STRING");
    }
    public static OAuthSettings LoadOAuthSettings()
    {
        return new OAuthSettings
        {
            ClientId = LoadRequiredValue("OAUTH_CLIENT_ID"),
            ClientSecret = LoadRequiredValue("OAUTH_CLIENT_SECRET"),
            Jwt = LoadJwtSettings()
        };
    }
    public static JwtSettings LoadJwtSettings()
    {
        var expirationMinutesValue = LoadRequiredValue("JWT_EXPIRATION_MINUTES");
        var expirationMinutes = int.Parse(expirationMinutesValue);
        return new JwtSettings
        {
            Issuer = LoadRequiredValue("JWT_ISSUER"),
            Audience = LoadRequiredValue("JWT_AUDIENCE"),
            SigningKey = LoadRequiredValue("JWT_SIGNING_KEY"),
            ExpirationMinutes = expirationMinutes
        };
    }
    public static string LoadDefaultAdminUsername()
    {
        return LoadRequiredValue("DEFAULT_ADMIN_USERNAME");
    }
    public static string LoadDefaultAdminPassword()
    {
        return LoadRequiredValue("DEFAULT_ADMIN_PASSWORD");
    }
    private static string LoadRequiredValue(string variableName)
    {
        var value = Environment.GetEnvironmentVariable(variableName);
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Environment variable '{variableName}' is not configured.");
        return value;
    }
}
