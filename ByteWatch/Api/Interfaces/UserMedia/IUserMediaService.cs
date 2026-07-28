using ByteWatch.Shared.DTOs.UserMedia;

namespace ByteWatch.Api.Interfaces.UserMedia;

public interface IUserMediaService
{
    Task<UserMediaDto?> AddAsync(string userId, CreateUserMediaDto dto);

    Task<List<UserMediaDto>> GetMyMediaAsync(string userId);

    Task<UserMediaDto?> UpdateAsync(string userId, string userMediaId, UpdateUserMediaDto dto);

    Task<bool> DeleteAsync(string userId, string userMediaId);
}