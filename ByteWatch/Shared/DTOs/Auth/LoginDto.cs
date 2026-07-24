namespace ByteWatch.Shared.DTOs.Auth;

public class LoginDto
{
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";

    public string DeviceName { get; set; } = null!;
    public string? DeviceId { get; set; }
    public string? Platform { get; set; }
}