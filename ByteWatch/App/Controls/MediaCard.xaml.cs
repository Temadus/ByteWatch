using System.Windows.Input;
using ByteWatch.App.Models;
using ByteWatch.App.Services;
using ByteWatch.App.Services.UI;

namespace ByteWatch.App.Controls;

public partial class MediaCard : ContentView
{
    private UISettings Settings =>
        Application.Current?
            .Handler?
            .MauiContext?
            .Services
            .GetService<UISettings>()
        ?? throw new InvalidOperationException("UISettings not registered.");

    private PosterService  PosterService =>
        Application.Current?
            .Handler?
            .MauiContext?
            .Services
            .GetService<PosterService>()
        ?? throw new InvalidOperationException("PosterService not registered");

    public MediaCard()
    {
        InitializeComponent();
    }

    // Title
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(MediaCard), "");

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    // Poster
    public static readonly BindableProperty PosterUrlProperty =
        BindableProperty.Create(
            nameof(PosterUrl),
            typeof(string),
            typeof(MediaCard),
            null,
            propertyChanged: OnPosterUrlChanged
        );

    private static void OnPosterUrlChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var card = (MediaCard)bindable;

        card.OnPropertyChanged(nameof(PosterImage));
    }

    public string? PosterUrl
    {
        get => (string?)GetValue(PosterUrlProperty);
        set => SetValue(PosterUrlProperty, value);
    }

    public ImageSource? PosterImage =>
        PosterService.GetPoster(PosterUrl);

    // Type
    public static readonly BindableProperty TypeProperty =
        BindableProperty.Create(nameof(Type), typeof(MediaItem.MediaType), typeof(MediaCard));
    
    public MediaItem.MediaType Type
    {
        get => (MediaItem.MediaType)GetValue(TypeProperty);
        set => SetValue(TypeProperty,value);
    }

    // Year
    public static readonly BindableProperty YearProperty =
        BindableProperty.Create(nameof(Year), typeof(string), typeof(MediaCard), "");

    public string Year
    {
        get => (string)GetValue(YearProperty);
        set => SetValue(YearProperty, value);
    }

    // Subtitle
    public static readonly BindableProperty SubtitleProperty =
        BindableProperty.Create(nameof(Subtitle), typeof(string), typeof(MediaCard), "");

    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    // RatingText
    public static readonly BindableProperty RatingTextProperty =
        BindableProperty.Create(nameof(RatingText), typeof(string), typeof(MediaCard), "");

    public string RatingText
    {
        get => (string)GetValue(RatingTextProperty);
        set => SetValue(RatingTextProperty, value);
    }

    // Progress
    public static readonly BindableProperty ProgressProperty =
        BindableProperty.Create(nameof(Progress), typeof(double), typeof(MediaCard), 0.0);

    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    // ProgressText
    public static readonly BindableProperty ProgressTextProperty =
        BindableProperty.Create(nameof(ProgressText), typeof(string), typeof(MediaCard), "");

    public string ProgressText
    {
        get => (string)GetValue(ProgressTextProperty);
        set => SetValue(ProgressTextProperty, value);
    }

    // AccentColor
    public static readonly BindableProperty AccentColorProperty =
        BindableProperty.Create(nameof(AccentColor), typeof(Color), typeof(MediaCard), default(Color));

    public Color AccentColor
    {
        get => (Color)GetValue(AccentColorProperty);
        set => SetValue(AccentColorProperty, value);
    }

    // Command (Tap)
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(MediaCard), null);

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    // Card size (depending on device)
    #region CardSize
    public static readonly BindableProperty CardWidthProperty =
    BindableProperty.Create(
        nameof(CardWidth),
        typeof(double),
        typeof(MediaCard),
        0.0
    );

    public double CardWidth
    {
        get
        {
            var value = (double)GetValue(CardWidthProperty);

            return value > 0
                ? value
                : Settings.MediaCardWitdh;
        }
        set => SetValue(CardWidthProperty, value);
    }

    public static readonly BindableProperty CardHeightProperty =
    BindableProperty.Create(
        nameof(CardHeight),
        typeof(double),
        typeof(MediaCard),
        0.0
    );

    public double CardHeight
    {
        get
        {
            var value = (double)GetValue(CardHeightProperty);

            return value > 0
                ? value
                : Settings.MediaCardHeight;
        }
        set => SetValue(CardHeightProperty, value);
    }

    public static readonly BindableProperty CardPosterHeightProperty =
    BindableProperty.Create(
        nameof(CardPosterHeight),
        typeof(double),
        typeof(MediaCard),
        0.0
    );

    public double CardPosterHeight
    {
        get
        {
            var value = (double)GetValue(CardPosterHeightProperty);

            return value > 0
                ? value
                : Settings.MediaCardPosterHeight;
        }
        set => SetValue(CardPosterHeightProperty, value);
    }

    public static readonly BindableProperty CardTitleFontSizeProperty =
    BindableProperty.Create(
        nameof(CardTitleFontSize),
        typeof(double),
        typeof(MediaCard),
        0.0
    );

    public double CardTitleFontSize
    {
        get
        {
            var value = (double)GetValue(CardTitleFontSizeProperty);

            return value > 0
                ? value
                : Settings.MediaCardTitleFontSize;
        }
        set => SetValue(CardTitleFontSizeProperty, value);
    }

    public static readonly BindableProperty CardMetaFontSizeProperty =
    BindableProperty.Create(
        nameof(CardMetaFontSize),
        typeof(double),
        typeof(MediaCard),
        0.0
    );

    public double CardMetaFontSize
    {
        get
        {
            var value = (double)GetValue(CardMetaFontSizeProperty);

            return value > 0
                ? value
                : Settings.MediaCardMetaFontSize;
        }
        set => SetValue(CardMetaFontSizeProperty, value);
    }

    public static readonly BindableProperty CardSpacingProperty =
    BindableProperty.Create(
        nameof(CardSpacing),
        typeof(double),
        typeof(MediaCard),
        0.0
        );
    
    public double CardSpacing
    {
        get
        {
            var value = (double)GetValue(CardSpacingProperty);

            return value > 0
                ? value
                : Settings.MediaCardSpacing;
        }
        set => SetValue(CardSpacingProperty, value);
    }
    #endregion
}