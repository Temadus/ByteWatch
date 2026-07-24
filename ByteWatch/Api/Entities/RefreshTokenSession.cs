using ByteWatch.Api.Identity;

namespace ByteWatch.Api.Entities;

public class RefreshTokenSession
{
    public Guid Id { get; set; }

    // User connection
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;

    // Token
    public string RefreshToken { get; set; } = null!;

    // Timeinformation
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    
    // Logout
    public DateTime? RevokedAt { get; set; }
    
    // Devices
    public string DeviceName { get; set; } = null!;
    public string? DeviceId { get; set; }
    public string? Platform { get; set; }
    
    // optional, usefull later
    public DateTime? LastUsedAt { get; set; }
}