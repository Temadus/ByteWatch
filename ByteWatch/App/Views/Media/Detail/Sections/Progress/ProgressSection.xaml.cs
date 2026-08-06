using ByteWatch.App.ViewModels.Progress;

namespace ByteWatch.App.Views.Media.Detail.Sections;

public partial class ProgressSection : ContentView
{
    public ProgressSection()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty ProgressProperty =
        BindableProperty.Create(
            nameof(Progress),
            typeof(ProgressViewModel),
            typeof(ProgressSection),
            null);

    public ProgressViewModel Progress
    {
        get => (ProgressViewModel)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }
}