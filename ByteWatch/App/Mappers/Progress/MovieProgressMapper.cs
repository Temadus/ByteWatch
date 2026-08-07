using ByteWatch.App.Mappers.Progress;
using ByteWatch.App.Services;
using ByteWatch.App.ViewModels.Progress;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.DTOs.UserMedia;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Mappers;

public static class MovieProgressMapper
{
    public static ProgressViewModel Map(MediaDto media, UserMediaDto? userMedia, UserMediaService userMediaService)
    {
        if (media.MovieDetails == null)
            return new ProgressViewModel(userMediaService);

        var totalSeconds =
            (media.MovieDetails.Hours * 3600)
            + (media.MovieDetails.Minutes * 60)
            + (media.MovieDetails.Seconds ?? 0);
        
        var watchedSeconds = userMedia?.Progress?.Current ?? 0;

        var percentage = totalSeconds == 0
            ? 0
            : watchedSeconds / totalSeconds * 100;

        var row = new ProgressRowViewModel
        {
            MediaId = media.Id,
            UserMediaId = userMedia?.Id,
                    
            Type = ProgressRowType.Movie,
            Title = media.Title,

            TotalText = ProgressTimeHelper.FormatSeconds(totalSeconds),
            TotalSeconds = totalSeconds,
            Progress = Math.Min(percentage / 100, 1)
        };
        
        row.SetInitialStatus(userMedia?.Status ?? WatchStatus.None);
        row.Current = watchedSeconds;
        var progress = new ProgressViewModel(userMediaService);
        progress.Rows.Add(row);
        progress.RegisterRow(row);

        return progress;
    }
}