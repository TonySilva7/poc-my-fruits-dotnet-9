using MyFruits.Application.DTOs;

namespace MyFruits.Application.Interfaces;

public interface IRefreshTokenStore
{
    RefreshTokenInfo Create(string subject, DateTime expiresAtUtc);
    bool TryGet(string token, out RefreshTokenInfo? info);
    void Revoke(string token);
}

public record RefreshTokenInfo(string Token, string Subject, DateTime ExpiresAtUtc);
