using ByteWatch.Api.Database;
using ByteWatch.Api.Entities;
using ByteWatch.Api.Identity;
using ByteWatch.Api.Interfaces.Friends;
using ByteWatch.Shared.DTOs.Friends;
using ByteWatch.Shared.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ByteWatch.Api.Services.Friends;

public class FriendService : IFriendService
{
    #region Dependency injection
    private readonly ByteWatchDbContext _db;
    public FriendService(ByteWatchDbContext db) 
    {
        _db = db;
    }
    #endregion
    #region Controller Methods
    #region Requests
    public async Task<bool> SendRequestAsync(string senderId, string receiverId)
    {
        if (senderId == receiverId)
            return false;
        
        var receiverExists = await _db.Users
            .AnyAsync(x => x.Id == receiverId);
        if (!receiverExists)
            return false;

        var alreadyFriends = await _db.FriendConnections
            .AnyAsync(x =>
            (
                x.UserAId == senderId &&
                x.UserBId == receiverId
            ) || (
                x.UserAId == receiverId &&
                x.UserBId == senderId
            ));
        if (alreadyFriends)
            return false;

        var exists = await _db.FriendRequests
            .AnyAsync(x =>
                (
                    (
                        x.SenderId == senderId &&
                        x.ReceiverId == receiverId
                    ) || (
                        x.SenderId == receiverId &&
                        x.ReceiverId == senderId
                    )
                )
                &&
                x.Status == FriendRequestStatus.Pending);
        if (exists)
            return false;

        var request = new FriendRequestEntity
        {
            SenderId = senderId,
            ReceiverId = receiverId
        };

        _db.FriendRequests.Add(request);
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> AcceptRequestAsync(string requestId, string userId)
    {
        var request = await _db.FriendRequests
            .FirstOrDefaultAsync(x =>   
                x.Id == requestId &&
                x.ReceiverId == userId &&
                x.Status == FriendRequestStatus.Pending &&
                x.ExpiresAt > DateTime.UtcNow);
        if (request == null)
            return false;

        var alreadyFriends = await _db.FriendConnections
            .AnyAsync(x =>
                (
                    x.UserAId == request.SenderId &&
                    x.UserBId == request.ReceiverId 
                ) || (
                    x.UserAId == request.ReceiverId &&
                    x.UserBId == request.SenderId
                ));
        if (alreadyFriends)
            return false;
        
        request.Status = FriendRequestStatus.Accepted;

        await DeclineOtherRequestsAsync(request.SenderId, request.ReceiverId);
        var connection = CreateConnection(request.SenderId, request.ReceiverId);
        _db.FriendConnections.Add(connection);
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> RejectRequestAsync(string requestId, string userId)
    {
        var request = await _db.FriendRequests
            .FirstOrDefaultAsync(x =>
                x.Id == requestId &&
                x.ReceiverId == userId &&
                x.Status == FriendRequestStatus.Pending &&
                x.ExpiresAt > DateTime.UtcNow);
        if (request == null)
            return false;

        request.Status = FriendRequestStatus.Declined;
        await DeclineOtherRequestsAsync(request.SenderId, request.ReceiverId);
        await _db.SaveChangesAsync();

        return true;
    }
    
    public async Task<IEnumerable<FriendRequestDto>> GetRequestsAsync(string userId)
    {
        return await _db.FriendRequests
            .Where(x =>
                x.ReceiverId == userId &&
                x.Status == FriendRequestStatus.Pending &&
                x.ExpiresAt > DateTime.UtcNow)
            .Select(x => new FriendRequestDto
            {
                Id = x.Id,
                SenderId = x.SenderId,
                SenderName = x.Sender.UserName!,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();
    }
    #endregion
    public async Task<bool> RemoveFriendAsync(string userId, string friendId)
    {
        var connection = await _db.FriendConnections
            .FirstOrDefaultAsync(x =>(
                x.UserAId == userId &&
                x.UserBId == friendId
            ) || (
                x.UserAId == friendId &&
                x.UserBId == userId
            ));
        if (connection == null)
            return false;
        
        _db.FriendConnections.Remove(connection);
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<FriendDto>> GetFriendsAsync(string userId)
    {
        return await _db.FriendConnections
            .Where(x =>
                x.UserAId == userId ||
                x.UserBId == userId)
            .Select(x => new FriendDto
            {
                Id =
                    x.UserAId == userId
                    ? x.UserBId
                    : x.UserAId,
                
                UserName =
                    x.UserAId == userId
                    ? x.UserB.UserName!
                    : x.UserA.UserName!
            })
            .ToListAsync();
    }
    #endregion
    #region Helper Methods
    private FriendConnectionEntity CreateConnection(string userA, string userB)
    {
        if (string.Compare(userA, userB) > 0)
        {
            (userA, userB) = (userB, userA);
        }

        return new FriendConnectionEntity
        {
            UserAId = userA,
            UserBId = userB
        };
    }
    private async Task DeclineOtherRequestsAsync(string userAId, string userBId)
    {
        var requests = await _db.FriendRequests
            .Where(x =>
                x.Status == FriendRequestStatus.Pending &&
                (
                    (
                        x.SenderId == userAId &&
                        x.ReceiverId == userBId 
                    ) || (
                        x.SenderId == userBId &&
                        x.ReceiverId == userAId
                    )
                ))
            .ToListAsync();
        foreach (var request in requests)
        {
            request.Status = FriendRequestStatus.Declined;
        }
    }
    #endregion
}