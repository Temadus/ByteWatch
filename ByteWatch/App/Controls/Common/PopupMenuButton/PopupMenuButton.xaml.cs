namespace ByteWatch.App.Controls.Common;

public partial class PopupMenuButton : ContentView
{
    public PopupMenuButton()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty ItemsProperty =
        BindableProperty.Create(
            nameof(Items),
            typeof(IList<string>),
            typeof(PopupMenuButton));

    public IList<string> Items
    {
        get => (IList<string>)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    private async void OnTapped(object sender, TappedEventArgs e)
    {
        if (Items == null || Items.Count == 0)
            return;

        var result = await Shell.Current.DisplayActionSheet("Options", "Cancel", null, Items.ToArray());

        if (result != "Cancel")
        {
            ItemsSelected?.Invoke(this, result);
        }
    }

    public event EventHandler<string>? ItemsSelected;
}