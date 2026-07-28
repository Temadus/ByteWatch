namespace ByteWatch.Api.Entities;

public class UserMediaEpisodeEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string UserMediaId { get; set; } = "";
    public UserMediaEntity UserMedia { get; set; } = null!;

    public string EpisodeId { get; set; } = "";

    public bool Watched { get; set; }
}