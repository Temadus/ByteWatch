using System.Windows.Input;
using ByteWatch.App.Models;

namespace ByteWatch.App.Controls;

public partial class SectionHeader : ContentView
{
    public SectionHeader()
    {
        InitializeComponent();
        BindingContext = this;
    }

    // Title
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(SectionHeader),
            default(string)
        );

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }
    
    // See all text
    public static readonly BindableProperty SeeAllTextProperty =
        BindableProperty.Create(
            nameof(SeeAllText),
            typeof(string),
            typeof(SectionHeader),
            "See all ->"
        );

    public string SeeAllText
    {
        get => (string)GetValue(SeeAllTextProperty);
        set => SetValue(SeeAllTextProperty, value);
    }
    
    // Color
    public static readonly BindableProperty TextColorProperty =
        BindableProperty.Create(
            nameof(TextColor),
            typeof(Color),
            typeof(SectionHeader),
            Colors.White
        );

    public Color TextColor
    {
        get => (Color)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }    
    
    // Category
    public static readonly BindableProperty CategoryProperty =
        BindableProperty.Create(
            nameof(Category),
            typeof(MediaData.MediaType),
            typeof(SectionHeader),
            MediaData.MediaType.Movie
        );

    public MediaData.MediaType Category
    {
        get => (MediaData.MediaType)GetValue(CategoryProperty);
        set => SetValue(CategoryProperty, value);
    }    
    
    // Command (click auf see all)
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(
            nameof(Command),
            typeof(ICommand),
            typeof(SectionHeader),
            null
        );

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    // Command Parameter
    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(
            nameof(CommandParameter),
            typeof(object),
            typeof(SectionHeader),
            null
        );

    public object CommandParameter
    {
        get => (object)GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    private void OnSeeAllTapped(object? sender, TappedEventArgs e)
    {
        if (Command?.CanExecute(Category) == true)
        {
            Command.Execute(Category);
        }
    }
}