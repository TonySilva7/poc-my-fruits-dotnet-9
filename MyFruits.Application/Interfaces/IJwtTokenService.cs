using System.Security.Claims;
using MyFruits.Application.DTOs;

namespace MyFruits.Application.Interfaces;

public interface IJwtTokenService
{
    AuthResponse GenerateTokens(string subject, IEnumerable<Claim> claims);
    ClaimsPrincipal? ValidateToken(string token, bool validateLifetime = true);
    bool TryRotateRefreshToken(string refreshToken, out AuthResponse? response);
}
