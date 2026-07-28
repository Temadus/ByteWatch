namespace ByteWatch.Api.Services.ExternalMedia.Options;

public class ExternalApiOptions
{
    public const string SectionName = "ExternalApis";
    public TmdbOptions Tmdb { get; set; } = new();
}

public class TmdbOptions
{
    public string ReadAccessToken { get; set; } = "";
}