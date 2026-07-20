namespace ByteWatch.Api.Entities.Book;

public class BookDetailsEntity
{
    public string Id { get; set; } = "";
    public int? PageCount { get; set; }
    public int? WordCount { get; set; }
    public int? CharacterCount { get; set; }
    public MediaEntity Media { get; set; } = null!;
    public List<ChapterEntity> Chapters { get; set; } = new();
}