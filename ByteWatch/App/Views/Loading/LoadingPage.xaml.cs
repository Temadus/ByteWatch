using ByteWatch.App.Services;

namespace ByteWatch.App.Views;

public partial class LoadingPage : ContentPage
{
    private readonly StartupService _startupService;

    public LoadingPage(StartupService startupService)
    {
        InitializeComponent();
        
        _startupService = startupService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _startupService.InitializeAsync();

        Application.Current.MainPage = new AppShell();
    }
}