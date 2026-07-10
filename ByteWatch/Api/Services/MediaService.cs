using ByteWatch.Api.DataBase;
using ByteWatch.Api.Interfaces;
using ByteWatch.Shared.DTOs;

namespace ByteWatch.Api.Service;

public class MediaService : IMediaService
{
    private readonly List<MediaDto> _media;

    public MediaService()
    {
        _media = MediaSeedData.GetMedia();
    }

    public List<MediaDto> GetAll()
    {
        return _media;
    }

    public MediaDto? GetById(string id)
    {
        return MediaSeedData
            .GetMedia()
            .FirstOrDefault(x => x.Id == id);
    }
}
