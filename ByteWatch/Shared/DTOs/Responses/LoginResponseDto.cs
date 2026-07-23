namespace ByteWatch.Shared.DTOs.Responses;

public class LoginResponseDto : BaseResponseDto
{
    public AuthTokensResponseDto Tokens { get; set; } = null!;
    public UserResponseDto User { get; set; } = new();
}