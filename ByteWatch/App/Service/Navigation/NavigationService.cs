using System.Text.Json;
using ByteWatch.App.Interfaces.Navigation;
using ByteWatch.App.Views.Authentication;
using ByteWatch.App.Views.Media;
using ByteWatch.App.Views.Media.Detail;
using ByteWatch.App.Views.Settings;

namespace ByteWatch.App.Services.Navigation;

public class NavigationService : INavigationService
{
    #region Dependency injection
    private readonly IServiceProvider _serviceProvider;
    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    #endregion
    public async Task GoToHomeAsync()
    {
        await Shell.Current.GoToAsync("//HomePage");
    }

    public async Task GoToMoviesAsync()
    {
        await Shell.Current.GoToAsync("//MoviesPage");
    }

    public async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    public async Task GoToMediaOverviewAsync(MediaFilter filter)
    {
        var json = Uri.EscapeDataString(JsonSerializer.Serialize(filter));

        await Shell.Current.GoToAsync($"{nameof(MediaOverviewPage)}?Filter={json}");
    }

    public async Task GoToMediaDetailAsync(string mediaId)
    {
        await Shell.Current.GoToAsync(
            nameof(MediaDetailPage),
            new Dictionary<string, object>
            {
                {
                    "MediaId",
                    mediaId
                }
            }
        );
    }

    public Task ShowLoginAsync()
    {
        Application.Current!.Windows[0].Page = _serviceProvider.GetRequiredService<LoginPage>();

        return Task.CompletedTask;
    }

    public Task ShowMainAppAsync()
    {
        Application.Current!.Windows[0].Page = _serviceProvider.GetRequiredService<AppShell>();

        return Task.CompletedTask;
    }

    public Task ShowSettingsAsync()
    {
        Application.Current!.Windows[0].Page = _serviceProvider.GetRequiredService<SettingsPage>();

        return Task.CompletedTask;
    }
}