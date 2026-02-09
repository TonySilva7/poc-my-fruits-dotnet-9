using System.Security.Claims;
using MyFruits.Application.DTOs;
using MyFruits.Application.Exceptions;
using MyFruits.Application.Interfaces;
using MyFruits.Application.Settings;
using Microsoft.Extensions.Options;

namespace MyFruits.Application.Services;

public class AuthService : IAuthService
{
    private readonly DemoUserSettings _userSettings;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(IOptions<DemoUserSettings> userOptions, IJwtTokenService jwtTokenService)
    {
        _userSettings = userOptions.Value;
        _jwtTokenService = jwtTokenService;
    }

    public Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        if (!IsValidUser(request.Username, request.Password))
        {
            throw new UnauthorizedException("Invalid credentials");
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, request.Username),
            new(ClaimTypes.Role, _userSettings.Role),
            new("uid", Guid.NewGuid().ToString()),
            new("scope", "api")
        };

        var response = _jwtTokenService.GenerateTokens(request.Username, claims);
        return Task.FromResult(response);
    }

    public AuthResponse RefreshToken(RefreshTokenRequest request)
    {
        if (_jwtTokenService.TryRotateRefreshToken(request.RefreshToken, out var response) && response is not null)
        {
            return response;
        }

        throw new UnauthorizedException("Invalid or expired refresh token");
    }

    private bool IsValidUser(string username, string password) =>
        string.Equals(username, _userSettings.Username, StringComparison.OrdinalIgnoreCase) &&
        password == _userSettings.Password;
}
