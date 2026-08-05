using ByteWatch.Shared.DTOs;
using ByteWatch.Shared.DTOs.UserMedia;

namespace ByteWatch.App.Interfaces.Data;

public interface IUserMediaDataSource
{
    Task<List<UserMediaDto>> GetUserMediaAsync();
    Task<UserMediaDto?> GetUserMediaByIdAsync(string Id);

    Task<UserMediaDto?> AddUserMediaAsync(CreateUserMediaDto dto);
    Task<UserMediaDto?> UpdateUserMediaAsync(string id, UpdateUserMediaDto dto);
    Task<bool> RemoveUserMediaAsync(string id);
}