using System.Collections.ObjectModel;
using System.Windows.Input;
using ByteWatch.App.Models;
using ByteWatch.App.Data;
using ByteWatch.App.Services;
using ByteWatch.App.Services.Navigation;

namespace ByteWatch.App.ViewModels;

public class MovieViewModel
{
    private readonly MediaService _mediaService;
    public ObservableCollection<MediaItem> MediaItems { get; set; }

    private readonly INavigationService _nav;

    public ICommand SeeAllCommand { get; }

    public MovieViewModel(MediaService mediaService, INavigationService nav)
    {
        _mediaService = mediaService;
        var items = _mediaService.GetFiltered(new MediaFilter
        {
            Type = MediaData.MediaType.Movie
        });

        _nav = nav;

        MediaItems = new ObservableCollection<MediaItem>(items);

        SeeAllCommand = new Command(async () =>
        {
            var filter = new MediaFilter
            {
                Type = MediaData.MediaType.Movie
            };

            await _nav.GoToMediaOverviewAsync(filter);
        });
    }

    private void OnSeeAllClicked(MediaData.MediaType type)
    {
        // Navigation later
        Console.WriteLine($"SEe All clicked: {type}");
    }
}