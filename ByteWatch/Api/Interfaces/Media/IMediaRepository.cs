using ByteWatch.Api.Entities;

namespace ByteWatch.Api.Interfaces.Media;

public interface IMediaRepository
{
    Task<List<MediaEntity>> GetAllAsync();
    Task<MediaEntity?> GetByIdAsync(string id);
    Task<MediaEntity> CreateAsync(MediaEntity media);
    Task<bool> UpdateAsync(string id, MediaEntity media);
    Task<bool> DeleteAsync(string id);
}