namespace ByteWatch.Shared.DTOs.Responses;

public class AuthTokensResponseDto
{
    public string AccessToken { get; set; } = "";
    public string RefreshToken { get; set; } = "";

    public DateTime AccessTokenExpiresAt { get; set; }
    public DateTime RefreshTokenExpiresAt { get; set; }
}