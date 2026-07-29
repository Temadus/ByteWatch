using ByteWatch.Shared.DTOs.Friends;

namespace ByteWatch.Api.Interfaces.Friends;

public interface IFriendService
{
    Task<bool> SendRequestAsync(string senderId, string receiverId);
    Task<bool> AcceptRequestAsync(string requestId, string userId);
    Task<bool> RejectRequestAsync(string requestId, string userId);
    Task<bool> RemoveFriendAsync(string userId, string friendId);
    Task<IEnumerable<FriendRequestDto>> GetRequestsAsync(string userId);
    Task<IEnumerable<FriendDto>> GetFriendsAsync(string userId);
}