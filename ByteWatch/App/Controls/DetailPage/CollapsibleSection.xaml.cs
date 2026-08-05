namespace ByteWatch.App.Controls.DetailPage;

public partial class CollapsibleSection : ContentView
{
    public CollapsibleSection()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(CollapsibleSection),
            string.Empty);
        
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly BindableProperty IsExpandedProperty =
        BindableProperty.Create(
            nameof(IsExpanded),
            typeof(bool),
            typeof(CollapsibleSection),
            true,
            propertyChanged: OnExpandedChanged);

    public bool IsExpanded
    {
        get => (bool)GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    public string Arrow => IsExpanded ? "▲" : "▼";

    private void HeaderTapped(object sender, TappedEventArgs e)
    {
        IsExpanded = !IsExpanded;
    }

    private static void OnExpandedChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var control = (CollapsibleSection)bindable;

        control.OnPropertyChanged(nameof(Arrow));
    }

    public static readonly BindableProperty SectionContentProperty =
        BindableProperty.Create(
            nameof(SectionContent),
            typeof(View),
            typeof(CollapsibleSection));

    public View? SectionContent
    {
        get => (View?)GetValue(SectionContentProperty);
        set => SetValue(SectionContentProperty, value);
    }
}