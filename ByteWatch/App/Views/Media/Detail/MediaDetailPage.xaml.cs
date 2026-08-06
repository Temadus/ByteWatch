using ByteWatch.App.Controls.Common.Popup;
using ByteWatch.App.ViewModels;

namespace ByteWatch.App.Views.Media.Detail;

[QueryProperty(nameof(MediaId), "MediaId")]
public partial class MediaDetailPage : ContentPage
{
    private readonly MediaDetailViewModel _viewModel;

    private string? _mediaId;

    public MediaDetailPage(MediaDetailViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = _viewModel = viewModel;

        PopupService.CurrentPopup = GlobalPopup;
    }

    public string MediaId
    {
        set
        {
           _mediaId = value;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!string.IsNullOrEmpty(_mediaId))
        {
            await _viewModel.LoadAsync(_mediaId);
        }
    }
}