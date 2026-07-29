namespace ByteWatch.Shared.DTOs.Friends;

public class FriendRequestDto
{
    public string Id { get; set; } = null!;

    public string SenderId { get; set; } = null!;
    public string SenderName { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}