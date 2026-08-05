using ByteWatch.App.Interfaces.Data;
using ByteWatch.Shared.DTOs.UserMedia;

namespace ByteWatch.App.Services;

public class UserMediaService
{
    #region Dependency injection
    private readonly IUserMediaDataSource _dataSource;
    public UserMediaService(IUserMediaDataSource dataSource)
    {
        _dataSource = dataSource;
    }
    #endregion

    private readonly List<UserMediaDto> _userMedia = new();

    public async Task InitializeAsync()
    {
        _userMedia.Clear();
        _userMedia.AddRange(await _dataSource.GetUserMediaAsync());
    }

    public IReadOnlyList<UserMediaDto> GetAll()
    {
        return _userMedia;
    }

    public UserMediaDto? GetByMediaId(string mediaId)
    {
        return _userMedia.FirstOrDefault(x => x.MediaId == mediaId);
    }

    public async Task<bool> AddAsync(string mediaId)
    {
        var result = await _dataSource.AddUserMediaAsync(new CreateUserMediaDto
        {
            MediaId = mediaId
        });
        if (result == null)
            return false;
        
        _userMedia.Add(result);

        return true;
    }

    public async Task<bool> UpdateAsync(string id, UpdateUserMediaDto dto)
    {
        var result = await _dataSource.UpdateUserMediaAsync(id, dto);
        if (result == null)
            return false;

        var old = _userMedia.FirstOrDefault(x => x.Id == id);
        if (old != null)
        {
            _userMedia.Remove(old);
            _userMedia.Add(result);
        }
        
        return true;
    }

    public async Task<bool> RemoveAsync(string id)
    {
        var success = await _dataSource.RemoveUserMediaAsync(id);
        if (!success)
            return false;

        await InitializeAsync();

        return true;
    }

    public void Clear()
    {
        _userMedia.Clear();
    }
}