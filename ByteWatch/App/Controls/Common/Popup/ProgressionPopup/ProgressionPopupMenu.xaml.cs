using ByteWatch.App.Models.Progress;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Controls.Common.Popup;

public partial class ProgressionPopupMenu : ContentView
{
    public ProgressionPopupMenu()
    {
        InitializeComponent();
    }

    public IList<WatchStatus> StatusOptions { get; } = Enum.GetValues<WatchStatus>();

    public static readonly BindableProperty CurrentStatusProperty =
        BindableProperty.Create(
            nameof(CurrentStatus),
            typeof(WatchStatus),
            typeof(ProgressionPopupMenu),
            WatchStatus.None,
            BindingMode.TwoWay);
    public WatchStatus CurrentStatus
    {
        get => (WatchStatus)GetValue(CurrentStatusProperty);
        set => SetValue(CurrentStatusProperty, value);
    }

    public static readonly BindableProperty CurrentProgressProperty =
        BindableProperty.Create(
            nameof(CurrentProgress),
            typeof(double),
            typeof(ProgressionPopupMenu),
            0d,
            BindingMode.TwoWay);
    public double CurrentProgress
    {
        get => (double)GetValue(CurrentProgressProperty);
        set => SetValue(CurrentProgressProperty, value);
    }

    public ProgressUpdateData GetData()
    {
        return new ProgressUpdateData
        {
            Status = CurrentStatus,
            Current = CurrentProgress
        };
    }
}