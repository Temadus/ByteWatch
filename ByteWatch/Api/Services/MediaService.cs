using ByteWatch.Api.Interfaces.Media;
using ByteWatch.Api.Mappers;
using ByteWatch.Shared.DTOs.Media;

namespace ByteWatch.Api.Services;

public class MediaService : IMediaService
{
    private readonly IMediaRepository _repository;

    public MediaService(IMediaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<MediaDto>> GetAllAsync()
    {
        var media = await _repository.GetAllAsync();

        return MediaMapper.ToDtoList(media);
    }
    public async Task<MediaDto?> GetByIdAsync(string id)
    {
        var media = await _repository.GetByIdAsync(id);

        if (media == null)
            return null;

        return MediaMapper.ToDto(media);
    }

    public async Task<MediaDto> CreateAsync(CreateMediaDto media)
    {
        var entity = MediaMapper.ToEntity(media);

        entity = await _repository.CreateAsync(entity);

        return MediaMapper.ToDto(entity);
    }
    public async Task<bool> UpdateAsync(string id, MediaDto media)
    {
        var entity = MediaMapper.ToEntity(media);

        return await _repository.UpdateAsync(id, entity);
    }
    public async Task<bool> DeleteAsync(string id)
    {
        return await _repository.DeleteAsync(id);
    }
}
