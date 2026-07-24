namespace PruebaVentusUlisesGlz.Application.Interfaces;

public interface IUserInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
