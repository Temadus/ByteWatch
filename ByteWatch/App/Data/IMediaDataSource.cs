using ByteWatch.Shared.DTOs;

namespace ByteWatch.App.Data;

public interface IMediaDataSource
{
    Task<List<MediaDto>> GetAllMediaAsync();

    Task<MediaDto?> GetMediaDataByIdAsync(string id);
}