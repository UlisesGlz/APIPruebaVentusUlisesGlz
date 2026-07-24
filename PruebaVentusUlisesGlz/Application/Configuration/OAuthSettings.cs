namespace PruebaVentusUlisesGlz.Application.Configuration;

public class OAuthSettings
{
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public JwtSettings Jwt { get; set; } = new();
}
