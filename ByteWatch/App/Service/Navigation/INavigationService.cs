namespace ByteWatch.App.Services.Navigation;

public interface INavigationService
{
    Task GoToHomeAsync();
    Task GoToMoviesAsync();
    Task GoBackAsync();

    Task GoToMediaOverviewAsync(MediaFilter filter);
    Task GoToMediaDetailAsync(string mediaId);
}