using ByteWatch.App.Data;
using ByteWatch.App.Models;

namespace ByteWatch.App.Services;

public class MediaService
{
    private readonly IMediaDataSource _dataSource;

    public MediaService(IMediaDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public List<MediaItem> GetAll()
    {
        return _dataSource.GetAllMedia();
    }

    public List<MediaItem> GetFiltered(MediaFilter filter)
    {
        var items = _dataSource.GetAllMedia();

        // type filter
        if(filter.Type != null)
        {
            items = items
                .Where(x => x.Type == filter.Type)
                .ToList();
        }

        // rating filter
        if(filter.MinRating != null)
        {
            items = items
                .Where(x => double.TryParse(x.RatingText?.Replace("★", "").Trim(), out var r)
                    && r >= filter.MinRating)
                .ToList();
        }

        // search filter
        if(filter.Type != null)
        {
            items = items
                .Where(x => x.Title.Contains(filter.SearchText,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // year filter
        if(filter.Year != null)
        {
            items = items
                .Where(x => x.Year == filter.Year)
                .ToList();
        }

        return items;
    }
}