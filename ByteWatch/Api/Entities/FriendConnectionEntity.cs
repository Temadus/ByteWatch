using ByteWatch.Api.Identity;

namespace ByteWatch.Api.Entities;

public class FriendConnectionEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string UserAId { get; set; } = null!;
    public ApplicationUser UserA { get; set; } = null!;

    public string UserBId { get; set; } = null!;
    public ApplicationUser UserB { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}