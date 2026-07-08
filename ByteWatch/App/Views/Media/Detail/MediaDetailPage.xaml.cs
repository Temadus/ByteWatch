namespace ByteWatch.App.Views.Media.Detail;

public partial class MediaDetailPage : ContentPage
{
    public MediaDetailPage()
    {
        InitializeComponent();

        BindingContext = this;
    }

    public string MediaTitle { get; set; } = "Title";
    public string PosterUrl { get; set; } = "";
    public string Description { get; set; } = "Description";
}