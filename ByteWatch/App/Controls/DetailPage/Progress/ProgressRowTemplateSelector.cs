using ByteWatch.App.ViewModels.Progress;

namespace ByteWatch.App.Controls.DetailPage.Progress;

public class ProgressRowTemplateSelector : DataTemplateSelector
{
    public DataTemplate MovieTemplate { get; set; } = null!;
    public DataTemplate SeasonTemplate { get; set; } = null!;
    public DataTemplate EpisodeTemplate { get; set; } = null!;
    public DataTemplate BookTemplate { get; set; } = null!;
    public DataTemplate ChapterTemplate { get; set; } = null!;

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        var row = (ProgressRowViewModel)item;

        return row.Type switch
        {
            ProgressRowType.Movie => MovieTemplate,
            ProgressRowType.Season => SeasonTemplate,
            ProgressRowType.Episode => EpisodeTemplate,
            ProgressRowType.Book => BookTemplate,
            ProgressRowType.Chapter => ChapterTemplate,

            _ => MovieTemplate
        };
    }
}