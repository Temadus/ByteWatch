using ByteWatch.App.Mappers.Progress;
using ByteWatch.App.ViewModels.Progress;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.DTOs.UserMedia;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Mappers;

public static class MovieProgressMapper
{
    public static ProgressViewModel Map(MediaDto media, UserMediaDto? userMedia)
    {
        if (media.MovieDetails == null)
            return new();

        var totalSeconds =
            (media.MovieDetails.Hours * 3600)
            + (media.MovieDetails.Minutes * 60)
            + (media.MovieDetails.Seconds ?? 0);
        
        var watchedSeconds = userMedia?.Progress?.Current ?? 0;

        var percentage = totalSeconds == 0
            ? 0
            : watchedSeconds / totalSeconds * 100;

        return new ProgressViewModel
        {
            Rows =
            {
                new ProgressRowViewModel
                {
                    Type = ProgressRowType.Movie,
                    Title = media.Title,
                    Status = userMedia?.Status ?? WatchStatus.None,
                    TotalText = ProgressTimeHelper.FormatSeconds(totalSeconds),
                    CurrentText = ProgressTimeHelper.FormatSeconds(watchedSeconds),
                    Progress = Math.Min(percentage / 100, 1)
                }
            }
        };
    }
}