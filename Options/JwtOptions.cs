namespace VideoShare.Api.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "VideoShare.Api";
    public string Audience { get; set; } = "VideoShare.Frontend";
    public int ExpirationMinutes { get; set; } = 1440;
}
