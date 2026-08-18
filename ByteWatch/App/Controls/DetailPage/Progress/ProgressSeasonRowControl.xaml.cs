using System.Windows.Input;
using ByteWatch.App.Controls.Common.Popup;
using ByteWatch.App.ViewModels.Progress;

namespace ByteWatch.App.Controls.DetailPage.Progress;

public partial class ProgressSeasonRowControl : ContentView
{
    public ProgressSeasonRowControl()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty ToggleCommandProperty =
        BindableProperty.Create(
            nameof(ToggleCommand),
            typeof(ICommand),
            typeof(ProgressSeasonRowControl));

    public ICommand ToggleCommand
    {
        get => (ICommand)GetValue(ToggleCommandProperty);
        set => SetValue(ToggleCommandProperty, value);
    }

    private void OnArrowTapped(object sender, TappedEventArgs e)
    {
        if (BindingContext is ProgressRowViewModel season)
        {
            season.ToggleCommand?.Execute(null);
        }
    }

    private void PopupButton_Clicked(object? sender, EventArgs e)
    {
        if (BindingContext is not ProgressRowViewModel row)
            return;
        
        var menu = new SeasonProgressPopupMenu
        {
            CurrentStatus = row.Status
        };

        var popup = PopupService.Show(menu);
        if (popup == null)
            return;

        EventHandler? handler = null;
        handler += (_, _) =>
        {
            popup.Closing -= handler;
            row.Status = menu.CurrentStatus;
        };

        popup.Closing += handler;
    }
}