using ByteWatch.App.Services;
using ByteWatch.App.ViewModels.Progress;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.DTOs.UserMedia;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Mappers.Progress;

public static class ProgressMapper
{
    public static ProgressViewModel Map(MediaDto media, UserMediaDto? userMedia, UserMediaService userMediaService)
    {
        return media.Type switch
        {
            MediaType.Movie => MovieProgressMapper.Map(media, userMedia, userMediaService),
            MediaType.Series => SeriesProgressMapper.Map(media, userMedia, userMediaService),
            MediaType.Book => BookProgressMapper.Map(media, userMedia, userMediaService),

            _ => new ProgressViewModel(userMediaService)
        };
    }
}