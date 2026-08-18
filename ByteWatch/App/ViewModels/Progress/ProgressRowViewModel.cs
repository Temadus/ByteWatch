using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ByteWatch.App.Mappers.Progress;
using ByteWatch.App.Models.Progress;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.ViewModels.Progress;

public class ProgressRowViewModel : INotifyPropertyChanged
{
    #region Core Data
    public string? UserMediaId { get; set; } 
    public string? MediaId { get; set; }
    
    public ProgressRowType Type { get; set; }
    
    private WatchStatus _status;
    public WatchStatus Status
    {
        get => _status;
        set
        {
            if (_status == value)
                return;
            
            _status = value;
            OnPropertyChanged();
        }
    }
    
    private double _current;
    public double Current
    {
        get => _current;
        set
        {
            if (_current == value)
                return;
            
            _current = value;

            CurrentText = ProgressTimeHelper.FormatSeconds(value);

            Progress = TotalSeconds <= 0
                ? 0
                : Math.Clamp(value / TotalSeconds, 0, 1);

            OnPropertyChanged();
            ProgressChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public string? ParentKey { get; set; }
    
    public event EventHandler? ProgressChanged;
    #endregion

    #region Dispay
    public string Title { get; set; } = "";
    public string TotalText { get; set; } = "";
    
    private string _currentText = "";
    public string CurrentText
    {
        get => _currentText;
        set
        {
            if (_currentText == value)
                return;
            
            _currentText = value;
            OnPropertyChanged();
        }
    }

    private double _progress;
    public double Progress
    {
        get => _progress;
        set
        {
            if (_progress == value)
                return;
            
            _progress = value;

            OnPropertyChanged();
            OnPropertyChanged(nameof(ProgressText));
        }
    }
    public string ProgressText => $"{Progress * 100:0}%";

    private double _totalSeconds;
    public double TotalSeconds
    {
        get => _totalSeconds;
        set
        {
            if (_totalSeconds == value)
                return;

            _totalSeconds = value;

            TotalText = ProgressTimeHelper.FormatSeconds(value);

            Progress = value <= 0
                ? 0
                : Math.Clamp(Current / value, 0, 1);

            OnPropertyChanged();
            OnPropertyChanged(nameof(TotalText));
        }
    }
    
    public int EpisodeNumber { get; set; }
    public string EpisodeTitle { get; set; } = "";
    private string _lastEpisodeText = "";
    public string LastEpisodeText
    {
        get => _lastEpisodeText;
        set
        {
            if (_lastEpisodeText == value)
                return;
            _lastEpisodeText = value;
            OnPropertyChanged();
        }
    }
    
    // for collapsible row
    private bool _isExpanded;
    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (_isExpanded == value)
                return;

            _isExpanded = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Arrow));
        }
    }
    private bool _isVisible = true;
    public bool IsVisible
    {
        get => _isVisible;
        set
        {
            if (_isVisible == value)
                return;
            
            _isVisible = value;
            OnPropertyChanged();
        }
    }

    public string Arrow => IsExpanded ? "▲" : "▼";
    #endregion

    #region Processing
    public ICommand? ToggleCommand { get; set; }
    
    public void SetInitialStatus(WatchStatus status)
    {
        _status = status;
    }

    public void ApplyProgress(ProgressUpdateData data)
    {
        Status = data.Status;
        Current = data.Current;

        ProgressChanged?.Invoke(this, EventArgs.Empty);
    }
    #endregion

    #region Infrastructure
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    #endregion
}