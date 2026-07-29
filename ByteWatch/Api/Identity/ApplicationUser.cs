using ByteWatch.Api.Entities;
using Microsoft.AspNetCore.Identity;

namespace ByteWatch.Api.Identity;

public class ApplicationUser : IdentityUser
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<RefreshTokenSession> RefreshSessions { get; set; } = new List<RefreshTokenSession>();

    public List<UserMediaEntity> UserMedias { get; set; } = new();

    public ICollection<FriendRequestEntity> SentFriendRequests { get; set; } = new List<FriendRequestEntity>();
    public ICollection<FriendRequestEntity> ReceivedFriendRequests { get; set; } = new List<FriendRequestEntity>();
}