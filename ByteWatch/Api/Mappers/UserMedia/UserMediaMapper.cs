using ByteWatch.Api.Entities;
using ByteWatch.Shared.DTOs.UserMedia;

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
            PosterUrl = entity.Media.PosterUrl,
            Type = entity.Media.Type,

            Status = entity.Status,
            UserRating = entity.UserRating,
            Progress = entity.Progress,

            AddedAt = entity.AddedAt
        };
    }
}