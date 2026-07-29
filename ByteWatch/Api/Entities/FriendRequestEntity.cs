using ByteWatch.Api.Identity;
using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.Entities;

public class FriendRequestEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string SenderId { get; set; } = null!;
    public ApplicationUser Sender { get; set; } = null!;

    public string ReceiverId { get; set; } = null!;
    public ApplicationUser Receiver { get; set; } = null!;

    public FriendRequestStatus Status { get; set; } = FriendRequestStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddDays(7);
}