using ByteWatch.Api.Services.ExternalMedia.Providers.Tmdb.Models;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.DTOs.Media.Movie;
using ByteWatch.Shared.DTOs.Media.Series;
using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.Mappers.ExternalMedia;

public static class TmdbMapper
{
    public static ExternalMediaDto MapMovie(TmdbMovieDetailsResponse movie)
    {
        return new ExternalMediaDto
        {
            ExternalProvider = ExternalProvider.Tmdb,
            ExternalId = movie.Id.ToString(),

            Title = movie.Title,
            Description = movie.Overview,

            Type = MediaType.Movie,
            
            Year = GetYear(movie.ReleaseDate),
            
            PosterUrl = CreatePosterUrl(movie.PosterPath),

            MovieDetails = new ExternalMovieDto
            {
                Hours = movie.Runtime / 60,
                Minutes = movie.Runtime % 60
            }
        };
    }
    public static ExternalMediaDto MapSeries(TmdbTvDetailsResponse series, List<TmdbSeasonResponse> seasons)
    {
        return new ExternalMediaDto
        {
            ExternalProvider = ExternalProvider.Tmdb,
            ExternalId = series.Id.ToString(),

            Title = series.Name,
            Description = series.Overview,

            Type = MediaType.Series,
            
            Year = GetYear(series.FirstAirDate),
            
            PosterUrl = CreatePosterUrl(series.PosterPath),

            SeriesDetails = new ExternalSeriesDto
            {
                Seasons = seasons
                    .Select(MapSeason)
                    .ToList()
            }
        };
    }

    private static ExternalSeasonDto MapSeason(TmdbSeasonResponse season)
    {
        return new ExternalSeasonDto
        {
            SeasonNumber = season.SeasonNumber,

            Episodes = season.Episodes
                .Select(MapEpisode)
                .ToList()
        };
    }
    private static ExternalEpisodeDto MapEpisode(TmdbEpisodeResult episode)
    {
        return new ExternalEpisodeDto
        {
            EpisodeNumber = episode.EpisodeNumber,
            Minutes = episode.Runtime
        };
    }

    public static ExternalMediaPreviewDto MapMoviePreview(TmdbMovieResult movie)
    {
        return new ExternalMediaPreviewDto
        {
            ExternalProvider = ExternalProvider.Tmdb,
            ExternalId = movie.Id.ToString(),

            Title = movie.Title,
            
            Type = MediaType.Movie,

            Year = GetYear(movie.ReleaseDate),

            PosterUrl = CreatePosterUrl(movie.PosterPath)
        };
    }
    public static ExternalMediaPreviewDto MapSeriesPreview(TmdbTvResult series)
    {
        return new ExternalMediaPreviewDto
        {
            ExternalProvider = ExternalProvider.Tmdb,
            ExternalId = series.Id.ToString(),

            Title = series.Title,
            
            Type = MediaType.Series,

            Year = GetYear(series.FirstAirDate),

            PosterUrl = CreatePosterUrl(series.PosterPath)
        };
    }
    
    private static string? GetYear(string? date)
    {
        if (string.IsNullOrWhiteSpace(date))
            return null;

        return date.Length >= 4
            ? date[..4]
            : null;
    }

    private static string? CreatePosterUrl(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return null;

        return $"https://image.tmdb.org/t/p/w500{path}";
    }
}