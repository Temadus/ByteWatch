namespace ByteWatch.Shared.DTOs.Auth;

public class ResetPasswordDto
{
    public string UserId { get; set; } = "";
    public string NewPassword { get; set; } = "";
}