using ByteWatch.App.Services;

namespace ByteWatch.App.Views;

public partial class LoadingPage : ContentPage
{
    private readonly AppShell _shell;
    private readonly StartupService _startupService;

    public LoadingPage(StartupService startupService, AppShell shell)
    {
        InitializeComponent();
        Console.WriteLine("LoadingPage created");
        
        _startupService = startupService;
        _shell = shell;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _startupService.InitializeAsync();

        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = _shell;
        }
    }
}