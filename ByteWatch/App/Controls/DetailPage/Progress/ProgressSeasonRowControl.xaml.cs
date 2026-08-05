using System.Windows.Input;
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
}