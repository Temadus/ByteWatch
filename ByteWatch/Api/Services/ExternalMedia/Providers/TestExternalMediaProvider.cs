using ByteWatch.Api.Interfaces.Media.ExternalMedia;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.Services.ExternalMedia.Providers;

public class TestExternalMediaProvider : IExternalMediaProvider
{
    public string ProviderName => "Test";

    public bool Supports(MediaType type)
    {
        return true;
    }

    public Task<List<ExternalMediaDto>> SearchAsync(string title, MediaType type)
    {
        var media = new List<ExternalMediaDto>
        {
            new()
            {
                ExternalProvider = ProviderName,
                ExternalId = "1",

                Title = "Breaking Bad",
                Description = "A chemistry teacher turns to manufacturing methamphetamine.",
                Type = MediaType.Series,

                Year = "2008",
                Creator = "Vince Gilligan",
                PosterUrl = ""
            },
            new()
            {
                ExternalProvider = ProviderName,
                ExternalId = "2",

                Title = "Interstellar",
                Description = "A team travels through a wormhole to save humanity.",
                Type = MediaType.Movie,

                Year = "2014",
                Creator = "Christopher Nolan",
                PosterUrl = ""
            }
        };

        return Task.FromResult(
            media.Where(x =>
                x.Type == type &&
                x.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
            .ToList()
        );
    }
}