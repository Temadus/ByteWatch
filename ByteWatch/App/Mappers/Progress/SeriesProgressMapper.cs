using System.Collections.ObjectModel;
using ByteWatch.App.Services;
using ByteWatch.App.ViewModels.Progress;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.DTOs.Media.Series;
using ByteWatch.Shared.DTOs.Progress;
using ByteWatch.Shared.DTOs.UserMedia;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Mappers;

public static class SeriesProgressMapper
{
    public static ProgressViewModel Map(MediaDto media, UserMediaDto? userMedia, UserMediaService userMediaService)
    {
        if (media.SeriesDetails == null)
            return new ProgressViewModel(userMediaService);
        
        var progressItems = userMedia?.Progress?.Items ?? new();
        var rows = new ObservableCollection<ProgressRowViewModel>();

        foreach (var season in media.SeriesDetails.Seasons)
        {
            var seasonKey = $"Season{season.SeasonNumber}";
            var seasonEpisodes = new List<ProgressRowViewModel>();

            foreach (var episode in season.Episodes)
            {
                var progress = progressItems.FirstOrDefault(x => x.Id == episode.Id);

                seasonEpisodes.Add(new ProgressRowViewModel
                {
                    Type = ProgressRowType.Episode,
                    MediaId = episode.Id,
                    EpisodeNumber = episode.EpisodeNumber,
                    EpisodeTitle = episode.Title ?? "",
                    Title = $"Episode {episode.EpisodeNumber}",
                    Status = progress?.Status ?? WatchStatus.Planned,
                    Current = progress?.Progress ?? 0,
                    TotalSeconds = ((episode.Minutes ?? 0) * 60) + (episode.Seconds ?? 0),
                    ParentKey = seasonKey,
                    IsVisible = false
                });
            }

            var lastWatchedEpisode = seasonEpisodes
                .Where(x =>
                    x.Status == WatchStatus.Watching ||
                    x.Status == WatchStatus.Completed)
                .OrderByDescending(x => x.EpisodeNumber)
                .FirstOrDefault();
            
            var completed = seasonEpisodes.Count(x => x.Status == WatchStatus.Completed);
            var seasonProgress = seasonEpisodes.Count == 0
                ? 0
                : (double)completed / seasonEpisodes.Count * 100;

            var seasonRow = new ProgressRowViewModel
            {
                Type = ProgressRowType.Season,
                Title = $"Season {season.SeasonNumber}",
                Status = seasonProgress == 100
                    ? WatchStatus.Completed
                    : seasonProgress > 0
                        ? WatchStatus.Watching
                        : WatchStatus.Planned,
                TotalText = $"{seasonEpisodes.Count} Episodes",
                CurrentText = $"{completed}/{seasonEpisodes.Count}",
                LastEpisodeText = lastWatchedEpisode?.Title ?? "",
                Progress = Math.Min(seasonProgress / 100, 1),
                ParentKey = seasonKey,
                IsExpanded = false,
                IsVisible = true
            };

            seasonRow.ToggleCommand = new Command(() =>
            {
                seasonRow.IsExpanded = !seasonRow.IsExpanded;

                foreach (var episode in seasonEpisodes)
                {
                    episode.IsVisible = seasonRow.IsExpanded;
                }
            });

            rows.Add(seasonRow);

            foreach (var episode in seasonEpisodes)
            {
                rows.Add(episode);
            }
        }

        return new ProgressViewModel(userMediaService)
        {
            Rows = rows
        };
    }

    private static double CalculateEpisodeProgress(ProgressItemDto? progress, EpisodeDto episode)
    {
        if (progress?.Progress == null)
            return 0;
        
        var totalSeconds = ((episode.Minutes ?? 0) * 60) + (episode.Seconds ?? 0);
        if (totalSeconds == 0)
            return 0;

        return Math.Min(progress.Progress.Value / totalSeconds * 100, 100);
    }

    private static string FormatEpisodeTime(EpisodeDto episode)
    {
        var minutes = episode.Minutes ?? 0;
        return $"{minutes}m";
    }

    private static string FormatEpisodeTime(double seconds)
    {
        var time = TimeSpan.FromSeconds(seconds);

        return $"{(int)time.TotalMinutes}m";
    }
}