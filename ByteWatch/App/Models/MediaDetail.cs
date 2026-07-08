namespace ByteWatch.App.Models;

public class MediaDetail
{  
    public string Id { get; set; } = "";

    // =============================
    //          Header
    // =============================
    public string Title { get; set; } = "";
    public string? PosterUrl { get; set; }
    public string? Description { get; set; }

    // Type
    public MediaData.MediaType Type { get; set; }

    // Rating
    public double UserRating { get; set; }


}