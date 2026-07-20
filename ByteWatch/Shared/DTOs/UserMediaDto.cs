using ByteWatch.Shared.Enums;

namespace ByteWatch.Shared.DTOs;

public class UserMediaDto
{
    public string Id { get; set; } = "";
    public string UserId { get; set; } = "";
    public string MediaId { get; set; } = "";
    public WatchStatus Status { get; set; } 
    public double? UserRating { get; set; } 
    public double Progresss { get; set; } 
    public DateTime AddedAt { get; set; } 
}