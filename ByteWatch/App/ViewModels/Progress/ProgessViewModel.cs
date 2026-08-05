using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ByteWatch.App.ViewModels.Progress;

public class ProgressViewModel
{
    public ObservableCollection<ProgressRowViewModel> Rows { get; set; } = new();
    public ICommand ToggleSeasonCommand { get; }

    public ProgressViewModel()
    {
        ToggleSeasonCommand = new Command<ProgressRowViewModel>(ToggleSeason);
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