using System.Collections.ObjectModel;
using System.Windows.Input;
using ByteWatch.App.Models;
using ByteWatch.App.Repositories;

namespace ByteWatch.App.ViewModels;

public class MovieViewModel
{
    private readonly MediaRepository _repository;
    public ObservableCollection<MediaItem> MediaItems { get; set; }

    public ICommand SeeAllCommand { get; }

    public MovieViewModel()
    {
        _repository = new MediaRepository();

        var items = _repository.GetAllMedia();
        MediaItems = new ObservableCollection<MediaItem>(items);

        SeeAllCommand = new Command<MediaItem.MediaType>(OnSeeAllClicked);
    }

    private void OnSeeAllClicked(MediaItem.MediaType type)
    {
        // Navigation later
        Console.WriteLine($"SEe All clicked: {type}");
    }
}