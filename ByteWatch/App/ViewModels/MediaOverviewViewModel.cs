using System.Collections.ObjectModel;
using ByteWatch.App.Models;
using ByteWatch.App.Services;
using ByteWatch.App.Services.UI;

namespace ByteWatch.App.ViewModels;

public class MediaOverviewViewModel
{
    public ObservableCollection<MediaItem> Items { get; }

    public double CardWidth { get; }
    
    public MediaOverviewViewModel(MediaService service, MediaFilter filter, UISettings uiSettings)
    {
        var result = service.GetFiltered(filter);

        Items = new ObservableCollection<MediaItem>(result);

        CardWidth = uiSettings.MediaCardWitdh;
    }
}