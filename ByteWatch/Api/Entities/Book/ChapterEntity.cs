namespace ByteWatch.Api.Entities.Book;

public class ChapterEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string BookMediaId { get; set; } = "";
    public int ChapterNumber { get; set; }

    // if Chapters exists,
    // PageCount need to be defined
    public int PageCount { get; set; }
    public BookDetailsEntity Book { get; set; } = null!;
}