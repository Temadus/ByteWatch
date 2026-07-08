using ByteWatch.App.Models;

namespace ByteWatch.App.Data;

public interface IMediaDataSource
{
    Task<List<MediaData>> GetAllMediaAsync();

    Task<MediaData?> GetMediaDataByIdAsync(string id);
}