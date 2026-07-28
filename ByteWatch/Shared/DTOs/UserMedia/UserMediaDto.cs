using ByteWatch.Shared.Enums;

namespace ByteWatch.Shared.DTOs.UserMedia;

public class UserMediaDto
{
    public string Id { get; set; } = "";
    public string MediaId { get; set; } = "";
    public string Title { get; set; } = "";
    public MediaType Type { get; set; }
    public WatchStatus Status { get; set; }
    public double? UserRating { get; set; }
    public double Progress { get; set; }
    public DateTime AddedAt { get; set; }
}