using ByteWatch.App.ViewModels;

namespace ByteWatch.App.Views.Media.Detail;

[QueryProperty(nameof(MediaId), "MediaId")]
public partial class MediaDetailPage : ContentPage
{
    private readonly MediaDetailViewModel _viewModel;

    public MediaDetailPage(MediaDetailViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = _viewModel = viewModel;
    }

    public string MediaId
    {
        set
        {
            _ = _viewModel.LoadAsync(value);
        }
    }
}