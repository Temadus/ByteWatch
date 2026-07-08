namespace ByteWatch.App.Views.Media.Detail.Sections;

public partial class MediaHeaderSection : ContentView
{
    public MediaHeaderSection()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(MediaHeaderSection),
            ""
        );

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly BindableProperty PosterUrlProperty =
        BindableProperty.Create(
            nameof(PosterUrl),
            typeof(string),
            typeof(MediaHeaderSection),
            null
        );

    public string? PosterUrl
    {
        get => (string?)GetValue(PosterUrlProperty);
        set => SetValue(PosterUrlProperty, value);
    }

    public static readonly BindableProperty DescriptionProperty =
        BindableProperty.Create(
            nameof(Description),
            typeof(string),
            typeof(MediaHeaderSection),
            ""
        );

    public string Description
    {
        get => (string)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }
}