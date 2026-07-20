namespace ByteWatch.Api.Entities.Movie;

public class MovieDetailsEntity
{
    public string Id { get; set; } = "";

    public int Hours { get; set; }
    public int Minutes { get; set; }
    public int? Seconds { get; set; }

    public MediaEntity Media { get; set; } = null!;
}