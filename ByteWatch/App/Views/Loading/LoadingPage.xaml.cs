using System.Data;
using ByteWatch.App.Services;
using ByteWatch.App.Services.Initialization;

namespace ByteWatch.App.Views;

public partial class LoadingPage : ContentPage
{
    #region Dependency injection
    private readonly StartupService _startupService;
    private readonly StartupStatusService _statusService;
    public LoadingPage(StartupService startupService,StartupStatusService statusService)
    {
        InitializeComponent();
        
        _startupService = startupService;
        _statusService = statusService;

        _statusService.StatusChanged += UpdateStatus;
    }
    #endregion

    private void UpdateStatus(string status)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            StatusLabel.Text = status;
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _startupService.InitializeAsync();
    }
}