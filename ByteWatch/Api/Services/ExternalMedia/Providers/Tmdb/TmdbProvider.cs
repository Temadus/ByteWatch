using ByteWatch.Api.Interfaces.Media.ExternalMedia;
using ByteWatch.Api.Mappers.ExternalMedia;
using ByteWatch.Api.Services.ExternalMedia.Options;
using ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb.Models;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.DTOs.Media.Movie;
using ByteWatch.Shared.DTOs.Media.Series;
using ByteWatch.Shared.Enums;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb;

public class TmdbProvider : IExternalMediaProvider
{
    private readonly HttpClient _httpClient;

    public TmdbProvider(HttpClient httpClient, IOptions<ExternalApiOptions> options)
    {
        _httpClient = httpClient;

        var token = options.Value.Tmdb.ReadAccessToken;

        _httpClient.BaseAddress =
            new Uri("https://api.themoviedb.org/3/");

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                token
            );
    }

    public ExternalProvider ProviderName => ExternalProvider.Tmdb;

    public bool Supports(MediaType type)
    {
        return type == MediaType.Movie
            || type == MediaType.Series;
    }

    public async Task<List<ExternalMediaPreviewDto>> SearchAsync(string title, MediaType type)
    {
        return type switch
        {
            MediaType.Movie => await SearchMovies(title),
            MediaType.Series => await SearchSeries(title),
            _ => []
        };
    }

    public async Task<ExternalMediaDto?> GetDetailsAsync(string ExternalId, MediaType type)
    {
        return type switch
        {
            MediaType.Movie => await GetMovieDetails(ExternalId),
            MediaType.Series => await GetSeriesDetails(ExternalId),
            _ => null
        };
    }

    #region Methodes
    private async Task<List<ExternalMediaPreviewDto>> SearchMovies(string title)
    {
        var response =
            await _httpClient.GetFromJsonAsync<TmdbSearchResponse<TmdbMovieResult>>($"search/movie?query={Uri.EscapeDataString(title)}&language=en-US&include_adult=false");

        if (response == null)
            return[];

        return response.Results
            .Take(10)
            .Select(TmdbMapper.MapMoviePreview)
            .ToList();
    }

    private async Task<List<ExternalMediaPreviewDto>> SearchSeries(string title)
    {
        var response =
            await _httpClient.GetFromJsonAsync<TmdbSearchResponse<TmdbTvResult>>($"search/tv?query={Uri.EscapeDataString(title)}&language=en-US&include_adult=false");

        if (response == null)
            return [];

                return response.Results
            .Take(10)
            .Select(TmdbMapper.MapSeriesPreview)
            .ToList();
    }
  
    private async Task<ExternalMediaDto?> GetMovieDetails(string id)
    {
        var movie =
            await _httpClient.GetFromJsonAsync<TmdbMovieDetailsResponse>($"movie/{id}?language=en-US");
        
        if (movie == null)
            return null;

        return TmdbMapper.MapMovie(movie);
    }

    private async Task<ExternalMediaDto?> GetSeriesDetails(string id)
    {
        var response = await _httpClient.GetAsync($"tv/{id}?language=en-US");
        var json = await response.Content.ReadAsStringAsync();

        var series = System.Text.Json.JsonSerializer.Deserialize<TmdbTvDetailsResponse>(json, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
            
        if (series == null)
            return null;

        var seasons = new List<TmdbSeasonResponse>();

        foreach (var season in series.Seasons)
        {
            var seasonDetails =
                await _httpClient.GetFromJsonAsync<TmdbSeasonResponse>($"tv/{id}/season/{season.SeasonNumber}?language=en-US");

            if (seasonDetails != null)
                seasons.Add(seasonDetails);
        }

        return TmdbMapper.MapSeries(series, seasons);
    }
    #endregion
}