namespace PruebaVentusUlisesGlz.Application.Interfaces;

public interface ISessionTokenValidator
{
    Task<bool> ValidateSessionAsync(string subject, string accessToken, CancellationToken cancellationToken = default);
}
