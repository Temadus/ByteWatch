using System.Text.Json;
using ByteWatch.App.Views.Home;
using ByteWatch.App.Views.Movies;
using ByteWatch.App.Views.Media;
using ByteWatch.App.Views.Media.Detail;
using ByteWatch.App.Services;

namespace ByteWatch.App.Services.Navigation;

public class NavigationService : INavigationService
{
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
}