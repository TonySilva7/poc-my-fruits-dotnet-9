using System.Collections.Concurrent;
using MyFruits.Application.Interfaces;

namespace MyFruits.Infrastructure.Stores;

public class InMemoryRefreshTokenStore : IRefreshTokenStore
{
    private readonly ConcurrentDictionary<string, RefreshTokenInfo> _tokens = new();

    public RefreshTokenInfo Create(string subject, DateTime expiresAtUtc)
    {
        var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        var info = new RefreshTokenInfo(token, subject, expiresAtUtc);
        _tokens[token] = info;
        return info;
    }

    public bool TryGet(string token, out RefreshTokenInfo? info)
    {
        var found = _tokens.TryGetValue(token, out info);
        if (found && info!.ExpiresAtUtc < DateTime.UtcNow)
        {
            _tokens.TryRemove(token, out _);
            info = null;
            return false;
        }

        return found;
    }

    public void Revoke(string token)
    {
        _tokens.TryRemove(token, out _);
    }
}
