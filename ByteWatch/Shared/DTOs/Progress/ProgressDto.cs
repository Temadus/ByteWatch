namespace ByteWatch.Shared.DTOs.Progress;

public class ProgressDto
{
    public ProgressType Type { get; set; }
    
    // for Movie
    public double Current { get; set; }

    // for Series/Book
    public List<ProgressItemDto> Items { get; set; } = new();
}