using System.Xml;
using ByteWatch.Api.Database;
using ByteWatch.Api.Entities;
using ByteWatch.Api.Entities.Book;
using ByteWatch.Api.Entities.Series;
using ByteWatch.Api.Interfaces.UserMedia;
using ByteWatch.Api.Mappers.UserMedia;
using ByteWatch.Shared.DTOs.Progress;
using ByteWatch.Shared.DTOs.UserMedia;
using ByteWatch.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace ByteWatch.Api.Services.UserMedia;

public class UserMediaService : IUserMediaService
{
    #region Dependency injection
    private readonly ByteWatchDbContext _db;

    public UserMediaService(ByteWatchDbContext db)
    {
        _db = db;
    }
    #endregion

    public async Task<UserMediaDto?> AddAsync(string userId, CreateUserMediaDto dto)
    {
        var media = await _db.Media
            .FirstOrDefaultAsync(x => x.Id == dto.MediaId);
        if (media == null)
            return null;

        var alreadyexisting = await _db.UserMedia
            .AnyAsync(x =>
                x.UserId == userId &&
                x.MediaId == dto.MediaId);
        if (alreadyexisting)
            return null;

        var userMedia = new UserMediaEntity
        {
            UserId = userId,
            MediaId = dto.MediaId,

            Status = WatchStatus.Planned,
            Progress = new UserMediaProgressEntity()
        };

        _db.UserMedia.Add(userMedia);
        await _db.SaveChangesAsync();

        userMedia.Media = media;
        return UserMediaMapper.Map(userMedia);
    }

    public async Task<List<UserMediaDto>> GetMyMediaAsync(string userId)
    {
        var userMedias = await _db.UserMedia
            .Include(x => x.Media)
            .Include(x => x.Progress)
                .ThenInclude(x => x.Episodes)
            .Include(x => x.Progress)
                .ThenInclude(x => x.Chapters)
            .Where(x => x.UserId == userId)
            .ToListAsync();

        return userMedias
            .Select(UserMediaMapper.Map)
            .ToList();
    }
    public async Task<UserMediaDto?> GetByMediaAsync(string userId, string mediaId)
    {
        var userMedia = await _db.UserMedia
            .Include(x => x.Media)
            .Include(x => x.Progress)
                .ThenInclude(x => x.Episodes)
            .Include(x => x.Progress)
                .ThenInclude(x => x.Chapters)
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.MediaId == mediaId);
        if (userMedia == null)
            return null;
        
        return UserMediaMapper.Map(userMedia);
    }
    public async Task<UserMediaDto?> GetAsync(string userId, string userMediaId)
    {
        var userMedia = await _db.UserMedia
            .Include(x => x.Media)
            .Include(x => x.Progress)
                .ThenInclude(x => x.Episodes)
            .Include(x => x.Progress)
                .ThenInclude(x => x.Chapters)
            .FirstOrDefaultAsync(x =>
                x.Id == userMediaId &&
                x.UserId == userId);
        if (userMedia == null)
            return null;
        
        return UserMediaMapper.Map(userMedia);
    }

    public async Task<bool> DeleteAsync(string userId, string userMediaId)
    {
        var userMedia = await _db.UserMedia
            .FirstOrDefaultAsync(x =>   
                x.Id == userMediaId &&
                x.UserId == userId);
        if (userMedia == null)
            return false;

        _db.UserMedia.Remove(userMedia);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<UserMediaDto?> UpdateAsync(string userId, string userMediaId, UpdateUserMediaDto dto)
    {
        var userMedia = await _db.UserMedia
            .Include(x => x.Media)
            .Include(x => x.Progress)
                .ThenInclude(x => x.Episodes)
            .Include(x => x.Progress)
                .ThenInclude(x => x.Chapters)
            .FirstOrDefaultAsync(x =>
                x.Id == userMediaId &&
                x.UserId == userId);
        if (userMedia == null)
            return null;

        if (dto.Status.HasValue)
            userMedia.Status = dto.Status.Value;
        if (dto.UserRating.HasValue)
            userMedia.UserRating = dto.UserRating;
        if (dto.Progress != null)
        {
            userMedia.Progress ??= new UserMediaProgressEntity();

            switch (dto.Progress.Type)
            {
                case ProgressType.Time:
                    userMedia.Progress.WatchedSeconds = dto.Progress.Current;
                    break;
                
                case ProgressType.Episodes:
                    userMedia.Progress.Episodes = dto.Progress.Items
                        .Select(x => new UserMediaEpisodeEntity
                        {
                            EpisodeId = x.Id,
                            Status = x.Status
                        })
                        .ToList();
                    break;

                case ProgressType.Chapters:
                    userMedia.Progress.Chapters = dto.Progress.Items
                        .Select(x => new UserMediaChapterEntity
                        {
                            ChapterId = x.Id,
                            Status = x.Status,
                            CurrentPage = x.Progress.HasValue
                                ? (int)x.Progress.Value
                                : null
                        })
                        .ToList();
                    break;
            } 
        }

        await _db.SaveChangesAsync();
        return UserMediaMapper.Map(userMedia);
    }
}