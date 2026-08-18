using ByteWatch.App.Controls.Common.Popup;
using ByteWatch.App.ViewModels.Progress;

namespace ByteWatch.App.Controls.DetailPage.Progress;

public partial class ProgressChapterRowControl : ContentView
{
    public ProgressChapterRowControl()
    {
        InitializeComponent();
    }

    private void PopupButton_Clicked(object? sender, EventArgs e)
    {
        if (BindingContext is not ProgressRowViewModel row)
            return;
        
        var menu = new ProgressionPopupMenu();
        menu.CurrentStatus = row.Status;
        menu.CurrentProgress = row.Current;
        menu.MaximumProgressSeconds = row.TotalSeconds;
        menu.Initialize();

        var popup = PopupService.Show(menu);
        if (popup == null)
            return;

        EventHandler? handler = null;
        handler += (_, _) =>
        {
            popup.Closing -= handler;
            var data = menu.GetData();
            row.ApplyProgress(data);
        };

        popup.Closing += handler;
    }
}