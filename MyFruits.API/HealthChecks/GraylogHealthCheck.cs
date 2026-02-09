using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using MyFruits.API.Models;

namespace MyFruits.API.HealthChecks;

public class GraylogHealthCheck : IHealthCheck
{
    private readonly GraylogSettings _settings;

    public GraylogHealthCheck(IOptions<GraylogSettings> options)
    {
        _settings = options.Value;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.Host))
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("Graylog host not configured."));
        }

        // Real connection testing should be added when credentials are available.
        return Task.FromResult(HealthCheckResult.Healthy($"Graylog configured at {_settings.Host}:{_settings.Port}"));
    }
}
