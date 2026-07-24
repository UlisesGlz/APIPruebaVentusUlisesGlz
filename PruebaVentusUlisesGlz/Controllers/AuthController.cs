using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaVentusUlisesGlz.Application.DTOs;
using PruebaVentusUlisesGlz.Application.Exceptions;
using PruebaVentusUlisesGlz.Application.Interfaces;

namespace PruebaVentusUlisesGlz.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IUserAuthService _userAuthService;
    private readonly IUserService _userService;
    public AuthController(IJwtTokenService jwtTokenService, IUserAuthService userAuthService, IUserService userService)
    {
        _jwtTokenService = jwtTokenService;
        _userAuthService = userAuthService;
        _userService = userService;
    }
    [AllowAnonymous]
    [HttpPost("token")]
    public ActionResult<TokenResponse> GetToken([FromBody] TokenRequest request)
    {
        return ExecuteTokenAction(() => _jwtTokenService.CreateToken(request));
    }
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var tokenResponse = await _userAuthService.LoginAsync(request, cancellationToken);
            return Ok(tokenResponse);
        }
        catch (TaskValidationException exception)
        {
            return StatusCode(exception.StatusCode, exception.Message);
        }
    }
    [AllowAnonymous]
    [HttpPost("users")]
    public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var createdUser = await _userService.CreateUserAsync(request, cancellationToken);
            return Created($"/api/auth/users/{createdUser.Id}", createdUser);
        }
        catch (TaskValidationException exception)
        {
            return StatusCode(exception.StatusCode, exception.Message);
        }
    }
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        try
        {
            var username = ReadAuthenticatedUsername();
            await _userAuthService.LogoutAsync(username, cancellationToken);
            return NoContent();
        }
        catch (TaskValidationException exception)
        {
            return StatusCode(exception.StatusCode, exception.Message);
        }
    }
    private ActionResult<TokenResponse> ExecuteTokenAction(Func<TokenResponse> tokenFactory)
    {
        try
        {
            var tokenResponse = tokenFactory();
            return Ok(tokenResponse);
        }
        catch (TaskValidationException exception)
        {
            return StatusCode(exception.StatusCode, exception.Message);
        }
    }
    private string ReadAuthenticatedUsername()
    {
        var username = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(username))
            throw new TaskValidationException("Authenticated user was not found.", 401);
        return username;
    }
}
