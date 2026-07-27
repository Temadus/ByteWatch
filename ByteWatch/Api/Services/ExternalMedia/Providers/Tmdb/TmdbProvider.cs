using ByteWatch.Api.Interfaces.Media.ExternalMedia;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.Enums;
using System.Net.Http.Json;

namespace ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb;

public class TmdbProvider : IExternalMediaProvider
{
    private readonly HttpClient _httpClient;

    public TmdbProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public string ProviderName => "TMDb";

    public bool Supports(MediaType type)
    {
        return type == MediaType.Movie
            || type == MediaType.Series;
    }

    public async Task<List<ExternalMediaDto>> SearchAsync(string title, MediaType type)
    {
        // TMDb API Call
        return [];
    }
}