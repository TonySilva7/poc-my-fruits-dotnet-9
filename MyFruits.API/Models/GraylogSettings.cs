namespace MyFruits.API.Models;

public sealed class GraylogSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 12201;
    public string Facility { get; set; } = "myfruits-api";
}
