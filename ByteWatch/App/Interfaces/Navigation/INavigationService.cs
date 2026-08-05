using ByteWatch.App.Services;

namespace ByteWatch.App.Interfaces.Navigation;

public interface INavigationService
{
    Task GoToHomeAsync();
    Task GoToMoviesAsync();
    Task GoBackAsync();

    Task GoToMediaOverviewAsync(MediaFilter filter);
    Task GoToMediaDetailAsync(string mediaId);

    Task ShowLoginAsync();
    Task ShowMainAppAsync();
}