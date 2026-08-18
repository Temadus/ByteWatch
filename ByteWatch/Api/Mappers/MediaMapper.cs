using ByteWatch.Api.Entities;
using ByteWatch.Api.Entities.Movie;
using ByteWatch.Api.Entities.Series;
using ByteWatch.Api.Entities.Book;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.DTOs.Media.Movie;
using ByteWatch.Shared.DTOs.Media.Series;
using ByteWatch.Shared.DTOs.Media.Book;
using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.Mappers;

public static class MediaMapper
{
    public static MediaDto ToDto(MediaEntity entity)
    {
        return new MediaDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            Type = entity.Type,
            SubType = entity.SubType,
            Year = entity.Year,
            PosterUrl = entity.PosterUrl,
            OverallRating = entity.OverallRating,
            Creator = entity.Creator,
            Tags = entity.Tags,

            MovieDetails = entity.MovieDetails == null
                ? null
                : ToMovieDetailsDto(entity.MovieDetails),

            SeriesDetails = entity.SeriesDetails == null
                ? null
                : ToSeriesDetailsDto(entity.SeriesDetails),

            BookDetails = entity.BookDetails == null
                ? null
                : ToBookDetailsDto(entity.BookDetails)
        };
    }
    private static MovieDetailsDto ToMovieDetailsDto(MovieDetailsEntity entity)
    {
        return new MovieDetailsDto
        {
            Hours = entity.Hours,
            Minutes = entity.Minutes,
            Seconds = entity.Seconds,
        };
    }
    private static SeriesDetailDto ToSeriesDetailsDto(SeriesDetailsEntity entity)
    {
        return new SeriesDetailDto
        {
            Seasons = entity.Seasons
                .Select(ToSeasonDto)
                .ToList(),
        };
    }
    private static SeasonDto ToSeasonDto(SeasonEntity entity)
    {
        return new SeasonDto
        {
            SeasonNumber = entity.SeasonNumber,
            Episodes = entity.Episodes
                .Select(ToEpisodeDto)
                .ToList()
        };
    }
    private static EpisodeDto ToEpisodeDto(EpisodeEntity entity)
    {
        return new EpisodeDto
        {
            Id = entity.Id,
            EpisodeNumber = entity.EpisodeNumber,

            Title = entity.Title,
            Description = entity.Description,

            Minutes = entity.Minutes,
            Seconds = entity.Seconds
        };
    }
    private static BookDetailsDto ToBookDetailsDto(BookDetailsEntity entity)
    {
        return new BookDetailsDto
        {
            Chapters = entity.Chapters
                .Select(ToChapterDto)
                .ToList()
        };
    }
    private static ChapterDto ToChapterDto(ChapterEntity entity)
    {
        return new ChapterDto
        {
            ChapterNumber = entity.ChapterNumber,
            Pages = entity.PageCount
        };
    }

    public static MediaEntity ToEntity(MediaDto dto)
    {
        var media = new MediaEntity
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            Type = dto.Type,
            SubType = dto.SubType,
            Year = dto.Year,
            PosterUrl = dto.PosterUrl,
            OverallRating = dto.OverallRating,
            Creator = dto.Creator,
            Tags = dto.Tags
        };

        if (dto.Type == MediaType.Movie && dto.MovieDetails != null)
        {
            media.MovieDetails = CreateMovieDetails(dto.MovieDetails, media.Id);
        }

        if (dto.Type == MediaType.Series && dto.SeriesDetails != null)
        {
            media.SeriesDetails = CreateSeriesDetails(dto.SeriesDetails, media.Id);
        }

        if (dto.Type == MediaType.Book && dto.BookDetails != null)
        {
            media.BookDetails = CreateBookDetails(dto.BookDetails, media.Id);
        }

        return media;
    }

    public static MediaEntity ToEntity(CreateMediaDto dto)
    {
        var media = new MediaEntity
        {
            Id = Guid.NewGuid().ToString(),
            Title = dto.Title,
            Description = dto.Description,
            Type = dto.Type,
            SubType = dto.SubType,
            Year = dto.Year,
            PosterUrl = dto.PosterUrl,
            OverallRating = dto.OverallRating,
            Creator = dto.Creator,
            Tags = dto.Tags
        };

        // Movie
        if (dto.Type == MediaType.Movie && dto.MovieDetails != null)
        {
            media.MovieDetails = CreateMovieDetails(dto.MovieDetails, media.Id);
        }
        // Series
        if (dto.Type == MediaType.Series && dto.SeriesDetails != null)
        {
            media.SeriesDetails = CreateSeriesDetails(dto.SeriesDetails, media.Id);
        }
        // Book
        if (dto.Type == MediaType.Book && dto.BookDetails != null)
        {
            media.BookDetails = CreateBookDetails(dto.BookDetails, media.Id);
        }

        return media;
    }
    private static MovieDetailsEntity CreateMovieDetails(MovieDetailsDto dto, string mediaId)
    {
        return new MovieDetailsEntity
        {
            Id = mediaId,
            Hours = dto.Hours,
            Minutes = dto.Minutes,
            Seconds = dto.Seconds
        };
    }
    private static SeriesDetailsEntity CreateSeriesDetails(SeriesDetailDto dto, string mediaId)
    {
        return new SeriesDetailsEntity
        {
            Id = mediaId,

            Seasons = dto.Seasons.Select(season => new SeasonEntity
            {
                Id = $"{mediaId}-{season.SeasonNumber}",
                SeriesMediaId = mediaId,
                SeasonNumber = season.SeasonNumber,

                Episodes = season.Episodes.Select(episode => new EpisodeEntity
                {
                    Id = $"{mediaId}-{season.SeasonNumber}-{episode.EpisodeNumber}",
                    SeasonId = $"{mediaId}-{season.SeasonNumber}",
                    EpisodeNumber = episode.EpisodeNumber,
                    Minutes = episode.Minutes,
                    Seconds = episode.Seconds
                }).ToList()
            }).ToList()
        };
    }
    private static BookDetailsEntity CreateBookDetails(BookDetailsDto dto, string mediaId)
    {
        return new BookDetailsEntity
        {
            Id = mediaId,

            PageCount = dto.Chapters.Any()
                ? dto.Chapters.Sum(x => x.Pages ?? 0)
                : null,

            Chapters = dto.Chapters.Select(chapter => new ChapterEntity
            {
                ChapterNumber = chapter.ChapterNumber,
                PageCount = chapter.Pages ?? 0
            }).ToList()
        };
    }


    public static List<MediaDto> ToDtoList(List<MediaEntity> entities)
    {
        return entities
            .Select(ToDto)
            .ToList();
    }

    public static List<MediaEntity> ToEntityList(List<MediaDto> dtos)
    {
        return dtos
            .Select(ToEntity)
            .ToList();
    }
}