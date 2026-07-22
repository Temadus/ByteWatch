namespace ByteWatch.Api.Identity;

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string SecretKey { get; set; } = "";
    public int ExpirationMinutes { get; set; }
    public int RefreshExpirationDays { get; set; }
}