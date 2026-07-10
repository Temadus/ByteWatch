using ByteWatch.Shared.DTOs;

namespace ByteWatch.Api.Interfaces;

public interface IMediaService
{
    List<MediaDto> GetAll();

    MediaDto? GetById(string id);

    MediaDto Create(MediaDto media);

    bool Update(string id, MediaDto media);
    bool UpdateProperty(string id, string property, string value);

    bool Delete(string id);
}