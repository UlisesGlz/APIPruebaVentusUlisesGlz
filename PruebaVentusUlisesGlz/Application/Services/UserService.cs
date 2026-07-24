using Microsoft.EntityFrameworkCore;
using PruebaVentusUlisesGlz.Application.DTOs;
using PruebaVentusUlisesGlz.Application.Exceptions;
using PruebaVentusUlisesGlz.Application.Interfaces;
using PruebaVentusUlisesGlz.Domain.Entities;
using PruebaVentusUlisesGlz.Infrastructure.Data;

namespace PruebaVentusUlisesGlz.Application.Services;

public class UserService : IUserService
{
    private const int BadRequestStatusCode = 400;
    private const int MinimumPasswordLength = 8;
    private readonly TaskDbContext _context;
    private readonly IPasswordHasherService _passwordHasherService;
    public UserService(TaskDbContext context, IPasswordHasherService passwordHasherService)
    {
        _context = context;
        _passwordHasherService = passwordHasherService;
    }
    public async Task<UserDto> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        ValidateCreateUserRequest(request);
        await EnsureUsernameIsAvailableAsync(request.Username, cancellationToken);
        var user = CreateUserWithHashedPassword(request.Username, request.Password);
        await PersistUserAsync(user, cancellationToken);
        return MapToUserDto(user);
    }
    private void ValidateCreateUserRequest(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
            throw new TaskValidationException("Username is required.", BadRequestStatusCode);
        if (string.IsNullOrWhiteSpace(request.Password))
            throw new TaskValidationException("Password is required.", BadRequestStatusCode);
        if (request.Password.Length < MinimumPasswordLength)
            throw new TaskValidationException("Password must be at least 8 characters long.", BadRequestStatusCode);
    }
    private async System.Threading.Tasks.Task EnsureUsernameIsAvailableAsync(string username, CancellationToken cancellationToken)
    {
        var usernameExists = await _context.Users.AnyAsync(user => user.Username == username, cancellationToken);
        if (usernameExists)
            throw new TaskValidationException("Username is already registered.", BadRequestStatusCode);
    }
    private User CreateUserWithHashedPassword(string username, string password)
    {
        var user = new User { Username = username };
        user.PasswordHash = _passwordHasherService.HashPassword(user, password);
        return user;
    }
    private async System.Threading.Tasks.Task PersistUserAsync(User user, CancellationToken cancellationToken)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);
    }
    private static UserDto MapToUserDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username
        };
    }
}
