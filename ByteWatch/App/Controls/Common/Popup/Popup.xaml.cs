namespace ByteWatch.App.Controls.Common.Popup;

public partial class Popup : ContentView
{
    public Popup()
    {
        InitializeComponent();
    }

    public event EventHandler? Closing;

    public static readonly BindableProperty IsOpenProperty =
        BindableProperty.Create(
            nameof(IsOpen),
            typeof(bool),
            typeof(Popup),
            false);
    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public static readonly BindableProperty PopupContentProperty =
        BindableProperty.Create(
            nameof(PopupContent),
            typeof(View),
            typeof(Popup),
            default(View));
    public View? PopupContent
    {
        get => (View?)GetValue(PopupContentProperty);
        set => SetValue(PopupContentProperty, value);
    }

    private void BackgroundTapped(object sender, TappedEventArgs e)
    {
        Close();
    }

    public void Show(View view)
    {
        PopupContent = view;
        IsOpen = true;
    }

    public void Close()
    {
        Closing?.Invoke(this, EventArgs.Empty);

        PopupContent = null;
        IsOpen = false;
    }
}