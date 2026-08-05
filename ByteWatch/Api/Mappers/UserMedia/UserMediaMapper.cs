using ByteWatch.Api.Entities;
using ByteWatch.Shared.DTOs.Progress;
using ByteWatch.Shared.DTOs.UserMedia;
using ByteWatch.Shared.Enums;
using Microsoft.AspNetCore.Http.Features;

namespace ByteWatch.Api.Mappers.UserMedia;

public static class UserMediaMapper
{
    public static UserMediaDto Map(UserMediaEntity entity)
    {
        return new UserMediaDto
        {
            Id = entity.Id,

            MediaId = entity.MediaId,

            Title = entity.Media.Title,
            Type = entity.Media.Type,

            Status = entity.Status,
            UserRating = entity.UserRating,

            Progress = MapProgress(entity),

            AddedAt = entity.AddedAt
        };
    }

    private static ProgressDto? MapProgress(UserMediaEntity entity)
    {
        if (entity.Progress == null)
            return null;

        return entity.Media.Type switch
        {
            MediaType.Movie => new ProgressDto
            {
                Type = ProgressType.Time,
                Current = entity.Progress.WatchedSeconds ?? 0
            },

            MediaType.Series => new ProgressDto
            {
                Type = ProgressType.Episodes,

                Items = entity.Progress.Episodes
                    .Select(x => new ProgressItemDto
                    {
                        Id = x.EpisodeId,
                        Status = x.Status,

                        SeasonNumber = x.Episode.Season.SeasonNumber,
                        EpisodeNumber = x.Episode.EpisodeNumber,
                    })
                    .ToList()
            },

            MediaType.Book => new ProgressDto
            {
                Type = ProgressType.Chapters,

                Items = entity.Progress.Chapters
                    .Select(x => new ProgressItemDto
                    {
                        Id = x.ChapterId,
                        Status = x.Status,

                        ChapterNumber = x.Chapter.ChapterNumber,

                        Progress = x.CurrentPage
                    })
                    .ToList()
            },

            _ => null
        };
    }
}