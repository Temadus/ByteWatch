using System.Collections.ObjectModel;
using System.Windows.Input;
using ByteWatch.App.Models;
using ByteWatch.App.Data;
using ByteWatch.App.Services;

namespace ByteWatch.App.ViewModels;

public class MovieViewModel
{
    private readonly MediaService _mediaService;
    public ObservableCollection<MediaItem> MediaItems { get; set; }

    public ICommand SeeAllCommand { get; }

    public MovieViewModel(MediaService mediaService)
    {
        _mediaService = mediaService;
        var items = _mediaService.GetFiltered(new MediaFilter
        {
            Type = MediaItem.MediaType.Movie
        });

        MediaItems = new ObservableCollection<MediaItem>(items);

        SeeAllCommand = new Command<MediaItem.MediaType>(OnSeeAllClicked);
    }

    private void OnSeeAllClicked(MediaItem.MediaType type)
    {
        // Navigation later
        Console.WriteLine($"SEe All clicked: {type}");
    }
}