using System.Collections.ObjectModel;
using ByteWatch.App.Services;
using ByteWatch.App.ViewModels.Progress;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.DTOs.UserMedia;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Mappers.Progress;

public static class BookProgressMapper
{
    public static ProgressViewModel Map(MediaDto media, UserMediaDto? userMedia, UserMediaService userMediaService)
    {
        if (media.BookDetails == null)
            return new ProgressViewModel(userMediaService);

        var progressItems = userMedia?.Progress?.Items ?? new();
        var rows = new ObservableCollection<ProgressRowViewModel>();

        foreach (var chapter in media.BookDetails.Chapters)
        {
            var progress = progressItems.FirstOrDefault(x => x.Id == chapter.Id);
            var pages = chapter.Pages ?? 0;
            var percentage = pages == 0
                ? 0
                : (progress?.Progress ?? 0) / pages * 100;

            rows.Add(new ProgressRowViewModel
            {
                Type = ProgressRowType.Chapter,
                Title = $"Chapter {chapter.ChapterNumber}",
                Status = progress?.Status ?? WatchStatus.Planned,
                TotalText = $"{pages} Pages",
                CurrentText = progress?.Progress != null
                    ? $"{progress.Progress}/{pages}"
                    : $"0/{pages}",
                Progress = Math.Min(percentage / 100, 1)
            });
        }

        return new ProgressViewModel(userMediaService)
        {
            Rows = rows
        };
    }
}