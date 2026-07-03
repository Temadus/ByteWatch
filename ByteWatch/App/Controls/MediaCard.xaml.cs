using System.Windows.Input;
using ByteWatch.App.Models;

namespace ByteWatch.App.Controls;

public partial class MediaCard : ContentView
{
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

    // Type
    public static readonly BindableProperty TypeProperty =
        BindableProperty.Create(nameof(Type), typeof(MediaItem), typeof(MediaCard));
    
    public MediaItem Type
    {
        get => (MediaItem)GetValue(TypeProperty);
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
}