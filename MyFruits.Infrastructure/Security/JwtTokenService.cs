using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MyFruits.Application.DTOs;
using MyFruits.Application.Interfaces;
using MyFruits.Application.Settings;

namespace MyFruits.Infrastructure.Security;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _settings;
    private readonly IRefreshTokenStore _refreshTokenStore;

    public JwtTokenService(IOptions<JwtSettings> options, IRefreshTokenStore refreshTokenStore)
    {
        _settings = options.Value;
        _refreshTokenStore = refreshTokenStore;
    }

    public AuthResponse GenerateTokens(string subject, IEnumerable<Claim> claims)
    {
        var signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SigningKey)),
            SecurityAlgorithms.HmacSha256);

        var expires = DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes);
        var jwt = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: signingCredentials);

        var handler = new JwtSecurityTokenHandler();
        var accessToken = handler.WriteToken(jwt);
        var refreshToken = _refreshTokenStore.Create(subject, DateTime.UtcNow.AddDays(_settings.RefreshTokenDays));

        return new AuthResponse(accessToken, refreshToken.Token, expires);
    }

    public ClaimsPrincipal? ValidateToken(string token, bool validateLifetime = true)
    {
        var handler = new JwtSecurityTokenHandler();
        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = validateLifetime,
            ValidIssuer = _settings.Issuer,
            ValidAudience = _settings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SigningKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        try
        {
            var principal = handler.ValidateToken(token, parameters, out _);
            return principal;
        }
        catch
        {
            return null;
        }
    }

    public bool TryRotateRefreshToken(string refreshToken, out AuthResponse? response)
    {
        response = null;
        if (!_refreshTokenStore.TryGet(refreshToken, out var info) || info is null)
        {
            return false;
        }

        if (info.ExpiresAtUtc < DateTime.UtcNow)
        {
            _refreshTokenStore.Revoke(refreshToken);
            return false;
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, info.Subject),
            new("scope", "api"),
            new("uid", Guid.NewGuid().ToString())
        };

        response = GenerateTokens(info.Subject, claims);
        _refreshTokenStore.Revoke(refreshToken);
        return true;
    }
}
