using ByteWatch.App.Data;
using ByteWatch.App.Models;
using ByteWatch.App.Services.Navigation;

namespace ByteWatch.App.Services;

public class MediaService
{
    private readonly IMediaDataSource _dataSource;
    private readonly INavigationService _navigationService;

    private List<MediaItem> _mediaItems = new();
    private bool _isInitialized;

    public MediaService(IMediaDataSource dataSource, INavigationService navigationService)
    {
        _dataSource = dataSource;
        _navigationService = navigationService;
    }

    public Task<List<MediaItem>> GetAllAsync()
    {
        EnsureInitialized();

        return Task.FromResult(
            _mediaItems
                .OrderBy(x => x.Title)
                .ToList()
        );
    }

    public List<MediaItem> GetFiltered(MediaFilter filter)
    {
        var items = _mediaItems.ToList();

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
        if(filter.SearchText != null)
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

    public async Task InitializeAsync()
    {
        var mediaData = await _dataSource.GetAllMediaAsync();

        await File.WriteAllTextAsync(
            "C:\\Temp\\media.txt",
            System.Text.Json.JsonSerializer.Serialize(mediaData,
                new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = true
                }));

        _mediaItems = mediaData
            .Select(media => new MediaItem
            {
                Id = media.Id,
                Title = media.Title,
                Type = media.Type,
                Year = media.Year ?? "",
                Subtitle = media.Subtitle,
                RatingText = media.RatingText,
                Progress = media.Progress,
                ProgressText = media.ProgressText,
                PosterUrl = media.PosterUrl,

                Command = new Command(async () =>
                {
                    await _navigationService.GoToMediaDetailAsync(media.Id);
                })
            })
            .ToList();
        
        _isInitialized  = true;
    }

    private void EnsureInitialized()
    {
        if (!_isInitialized)
            throw new InvalidOperationException("MediaService not initialized yet.");
    }
}