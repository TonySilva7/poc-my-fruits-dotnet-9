namespace MyFruits.Application.Settings;

public sealed class JwtSettings
{
    public string Issuer { get; set; } = "myfruits-api";
    public string Audience { get; set; } = "myfruits-clients";
    public string SigningKey { get; set; } = "<super-secret-key-change-me>";
    public int AccessTokenMinutes { get; set; } = 60;
    public int RefreshTokenDays { get; set; } = 7;
}
