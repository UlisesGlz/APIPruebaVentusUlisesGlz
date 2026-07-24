using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PruebaVentusUlisesGlz.Application.Configuration;
using PruebaVentusUlisesGlz.Application.Interfaces;
using PruebaVentusUlisesGlz.Domain.Entities;
using PruebaVentusUlisesGlz.Infrastructure.Data;

namespace PruebaVentusUlisesGlz.Application.Services;

public class UserInitializer : IUserInitializer
{
    private readonly TaskDbContext _context;
    private readonly IPasswordHasherService _passwordHasherService;
    public UserInitializer(TaskDbContext context, IPasswordHasherService passwordHasherService)
    {
        _context = context;
        _passwordHasherService = passwordHasherService;
    }
    public async System.Threading.Tasks.Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var hasUsers = await _context.Users.AnyAsync(cancellationToken);
        if (hasUsers)
            return;
        var defaultUser = BuildDefaultUser();
        _context.Users.Add(defaultUser);
        await _context.SaveChangesAsync(cancellationToken);
    }
    private User BuildDefaultUser()
    {
        var username = EnvironmentSettingsLoader.LoadDefaultAdminUsername();
        var password = EnvironmentSettingsLoader.LoadDefaultAdminPassword();
        var user = new User { Username = username };
        user.PasswordHash = _passwordHasherService.HashPassword(user, password);
        return user;
    }
}
