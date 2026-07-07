using System.Text.Json;
using ByteWatch.App.Services;
using ByteWatch.App.Services.UI;
using ByteWatch.App.ViewModels;

namespace ByteWatch.App.Views.Media;

[QueryProperty(nameof(FilterJson), "filter")]
public partial class MediaOverviewPage : ContentPage
{
    private readonly MediaService _mediaService;
    private readonly UISettings _uiSettings;

    public string? FilterJson { get; set; }

    public MediaOverviewPage(MediaService mediaService, UISettings uiSettings)
    {
        InitializeComponent();
        _mediaService = mediaService;
        _uiSettings = uiSettings;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        MediaFilter filter = new();

        if (!string.IsNullOrEmpty(FilterJson))
        {
            var json = Uri.UnescapeDataString(FilterJson);

            filter = JsonSerializer.Deserialize<MediaFilter>(json) ?? new MediaFilter();
        }

        BindingContext = new MediaOverviewViewModel(_mediaService, filter, _uiSettings);
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
    
        UpdateGridColumns(width);
    }

    private void UpdateGridColumns(double width)
    {
        if (width <= 0)
            return;

        var cardWidth = _uiSettings.MediaCardWitdh;
        var spacing = _uiSettings.MediaCardSpacing;

        var columns = (int)(width / (cardWidth + spacing));

        if (columns < 1)
            columns = 1;

            MediaGridLayout.Span = columns;
    }
}