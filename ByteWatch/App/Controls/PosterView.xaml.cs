using ByteWatch.App.Services;

namespace ByteWatch.App.Controls;

public partial class PosterView : ContentView
{
    public PosterView()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty PosterUrlProperty =
        BindableProperty.Create(
            nameof(PosterUrl),
            typeof(string),
            typeof(PosterView),
            null,
            propertyChanged: OnPosterUrlChanged
        );

    private static void OnPosterUrlChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var control = (PosterView)bindable;

        control.CurrentImage =
           PosterService.GetPoster(control.PosterUrl);
    }

    public string? PosterUrl
    {
        get => (string?)GetValue(PosterUrlProperty);
        set => SetValue(PosterUrlProperty, value);
    }

    private ImageSource? _currentImage;

    public ImageSource? CurrentImage
    {
        get => _currentImage;
        private set
        {
            _currentImage = value;
            OnPropertyChanged();
        }
    }

    public static readonly BindableProperty PosterHeightProperty =
        BindableProperty.Create(
            nameof(PosterHeight),
            typeof(int),
            typeof(PosterView),
            200
        );

    public int PosterHeight
    {
        get => (int)GetValue(PosterHeightProperty);
        set => SetValue(PosterHeightProperty, value);
    }

    public static readonly BindableProperty PosterCornerRadiusProperty =
        BindableProperty.Create(
            nameof(PosterCornerRadius),
            typeof(int),
            typeof(PosterView),
            10
        );

    public int PosterCornerRadius
    {
        get => (int)GetValue(PosterCornerRadiusProperty);
        set => SetValue(PosterCornerRadiusProperty, value);
    }
}