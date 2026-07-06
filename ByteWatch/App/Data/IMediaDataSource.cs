using ByteWatch.App.Models;

namespace ByteWatch.App.Data;

public interface IMediaDataSource
{
    List<MediaItem> GetAllMedia();
}