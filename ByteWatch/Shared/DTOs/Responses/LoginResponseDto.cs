namespace ByteWatch.Shared.DTOs.Responses;

public class LoginResponseDto : BaseResponseDto
{
    public AuthTokensResponseDto? Tokens { get; set; }
    public UserResponseDto? User { get; set; }
}