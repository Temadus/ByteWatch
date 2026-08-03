using System.Data;
using ByteWatch.App.Services;
using ByteWatch.App.Services.Initialization;

namespace ByteWatch.App.Views;

public partial class LoadingPage : ContentPage
{
    #region Dependency injection
    private readonly StartupService _startupService;
    private readonly StartupStatusService _statusService;
    private readonly AppShell _shell;
    public LoadingPage(StartupService startupService,StartupStatusService statusService, AppShell shell)
    {
        InitializeComponent();
        
        _startupService = startupService;
        _statusService = statusService;
        _shell = shell;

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

        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = _shell;
        }
    }
}