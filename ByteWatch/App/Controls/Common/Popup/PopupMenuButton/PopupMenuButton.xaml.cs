namespace ByteWatch.App.Controls.Common.Popup;

public partial class PopupMenuButton : ContentView
{
    public PopupMenuButton()
    {
        InitializeComponent();
    }

    public event EventHandler? Clicked;

    private void OnTapped(object sender, TappedEventArgs e)
    {
        Clicked?.Invoke(this, EventArgs.Empty);
    }
}