using System.Collections.ObjectModel;
using System.Windows.Input;
using ByteWatch.App.Services;
using ByteWatch.Shared.DTOs.Progress;
using ByteWatch.Shared.DTOs.UserMedia;

namespace ByteWatch.App.ViewModels.Progress;

public class ProgressViewModel
{
    #region Dependency injection
    private readonly UserMediaService _userMediaService;
    public ProgressViewModel(UserMediaService userMediaService)
    {
        _userMediaService = userMediaService;
        ToggleSeasonCommand = new Command<ProgressRowViewModel>(ToggleSeason);
    }

    public string? MediaId { get; private set; }
    public void SetMedia(string mediaId)
    {
        MediaId = mediaId;
    }
    #endregion

    public ObservableCollection<ProgressRowViewModel> Rows { get; set; } = new();

    public ICommand ToggleSeasonCommand { get; }


    private readonly HashSet<ProgressRowViewModel> _registeredRows = new();
    public void RegisterRow(ProgressRowViewModel row)
    {
        if (!_registeredRows.Add(row))
            return;

        row.ProgressChanged += async (_, _) =>
        {
            await UpdateRowAsync(row);
        };
    }

    public async Task UpdateRowAsync(ProgressRowViewModel row)
    {
        if (string.IsNullOrWhiteSpace(MediaId))
            return;
    
        if (row.UserMediaId == null)
        {
            var userMedia  = await _userMediaService.GetOrCreateAsync(MediaId);
            if (userMedia  == null)
                return;

            row.UserMediaId = userMedia.Id;
        }
        if (row.UserMediaId == null)
            return;

        await _userMediaService.UpdateAsync(row.UserMediaId, new UpdateUserMediaDto
        {
            Status = row.Status,
            Progress = new ProgressDto
            {
                Type = ProgressType.Time,
                Current = row.Current
            }
        });
    }

    public void ToggleSeason(ProgressRowViewModel season)
    {
        if (season.Type != ProgressRowType.Season)
            return;

        season.IsExpanded = !season.IsExpanded;

        var seasonNumber = season.Title.Replace("Season ", "");
        var seasonKey = $"Season{seasonNumber}";

        foreach (var row in Rows)
        {
            if (row.ParentKey == seasonKey)
            {
                row.IsVisible = season.IsExpanded;
            }
        }
    }
}