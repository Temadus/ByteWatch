using ByteWatch.Api.Identity;
using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.Entities;

public class UserMediaEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string UserId { get; set; } = "";
    public ApplicationUser User { get; set; } = null!;

    public string MediaId { get; set; } = "";
    public MediaEntity Media { get; set; } = null!;

    public WatchStatus Status { get; set; }
    public double? UserRating { get; set; }
    public double Progress { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    // Series progress
    public List<UserMediaEpisodeEntity> Episodes { get; set; } = new();
}