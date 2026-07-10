using ByteWatch.Shared.DTOs;

namespace ByteWatch.Api.Interfaces;

public interface IMediaService
{
    List<MediaDto> GetAll();

    MediaDto? GetById(string id);
}