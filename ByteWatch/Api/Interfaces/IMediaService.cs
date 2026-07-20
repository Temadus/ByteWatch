using ByteWatch.Shared.DTOs;

namespace ByteWatch.Api.Interfaces;

public interface IMediaService
{
    Task<List<MediaDto>> GetAllAsync();
    Task<MediaDto?> GetByIdAsync(string id);
    Task<MediaDto> CreateAsync(CreateMediaDto media);
    Task<bool> UpdateAsync(string id, MediaDto media);
    Task<bool> DeleteAsync(string id);
}