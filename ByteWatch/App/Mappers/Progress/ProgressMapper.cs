using ByteWatch.App.ViewModels.Progress;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.DTOs.UserMedia;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Mappers.Progress;

public static class ProgressMapper
{
    public static ProgressViewModel Map(MediaDto media, UserMediaDto? userMedia)
    {
        return media.Type switch
        {
            MediaType.Movie => MovieProgressMapper.Map(media, userMedia),
            MediaType.Series => SeriesProgressMapper.Map(media, userMedia),
            MediaType.Book => BookProgressMapper.Map(media, userMedia),

            _ => new()
        };
    }
}