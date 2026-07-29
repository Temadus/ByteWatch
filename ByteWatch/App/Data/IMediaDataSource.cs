using ByteWatch.Shared.DTOs.Media;

namespace ByteWatch.App.Data;

public interface IMediaDataSource
{
    Task<List<MediaDto>> GetAllMediaAsync();

    Task<MediaDto?> GetMediaDataByIdAsync(string id);
}