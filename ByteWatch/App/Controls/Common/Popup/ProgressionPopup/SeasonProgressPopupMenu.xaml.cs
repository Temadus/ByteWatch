using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Controls.Common.Popup;

public partial class SeasonProgressPopupMenu : ContentView
{
    public SeasonProgressPopupMenu()
    {
        InitializeComponent();
    }

    public IList<WatchStatus> StatusOptions { get; } = Enum.GetValues<WatchStatus>();
    public static readonly BindableProperty CurrentStatusProperty =
        BindableProperty.Create(
            nameof(CurrentStatus),
            typeof(WatchStatus),
            typeof(SeasonProgressPopupMenu),
            WatchStatus.None,
            BindingMode.TwoWay);
    public WatchStatus CurrentStatus
    {
        get => (WatchStatus)GetValue(CurrentStatusProperty);
        set => SetValue(CurrentStatusProperty, value);
    }
}