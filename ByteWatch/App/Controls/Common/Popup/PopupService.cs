namespace ByteWatch.App.Controls.Common.Popup;

public static class PopupService
{
    public static Popup? CurrentPopup { get; set; }
    public static Popup? Show(View content)
    {
        if (CurrentPopup == null)
            return null;

        CurrentPopup.Show(content);
        return CurrentPopup;
    }

    public static void Close()
    {
        CurrentPopup?.Close();
    }
}