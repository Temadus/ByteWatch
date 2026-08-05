using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.ViewModels.Progress;

public class ProgressRowViewModel : INotifyPropertyChanged
{
    public string Title { get; set; } = "";
    public ProgressRowType Type { get; set; }
    public WatchStatus Status { get; set; }

    // Display left
    public string TotalText { get; set; } = "";

    // Display right
    public string CurrentText { get; set; } = "";
    public double Progress { get; set; }
    public string ProgressText => $"{Progress * 100:0}%";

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

    public string? ParentKey { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public ICommand? ToggleCommand { get; set; }
}