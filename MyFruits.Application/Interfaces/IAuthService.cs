using MyFruits.Application.DTOs;

namespace MyFruits.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    AuthResponse RefreshToken(RefreshTokenRequest request);
}
