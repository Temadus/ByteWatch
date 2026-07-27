using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.DTOs.Media.Movie;
using ByteWatch.Shared.DTOs.Media.Series;
using ByteWatch.Shared.DTOs.Media.Book;
using ByteWatch.Shared.Enums;

namespace ByteWatch.Api.DataBase;

public static class MediaSeedData
{
    public static List<CreateMediaDto> GetMedia()
    {
        return new()
        {
            // =========================
            // MOVIES
            // =========================

            new CreateMediaDto
            {
                Title = "Interstellar",
                Description = "A team of explorers travels through a wormhole near Saturn in search of a new home for humanity.",
                Type = MediaType.Movie,
                Year = "2014",
                PosterUrl = "https://example.com/interstellar.jpg",
                OverallRating = 8.8,
                Creator = "Christopher Nolan",
                Tags = "Sci-Fi, Space",

                MovieDetails = new MovieDetailsDto
                {
                    Hours = 2,
                    Minutes = 49,
                    Seconds = 0
                }
            },

            new CreateMediaDto
            {
                Title = "Inception",
                Description = "A thief enters dreams to steal secrets.",
                Type = MediaType.Movie,
                Year = "2010",
                PosterUrl = "https://example.com/inception.jpg",
                OverallRating = 8.8,
                Creator = "Christopher Nolan",
                Tags = "Sci-Fi, Thriller",

                MovieDetails = new MovieDetailsDto
                {
                    Hours = 2,
                    Minutes = 28,
                    Seconds = 35
                }
            },

            new CreateMediaDto
            {
                Title = "Your Name",
                Description = "Two teenagers mysteriously swap bodies.",
                Type = MediaType.Movie,
                SubType = MediaSubType.Manga,
                Year = "2016",
                PosterUrl = "https://example.com/yourname.jpg",
                OverallRating = 8.4,
                Creator = "Makoto Shinkai",
                Tags = "Anime, Romance",

                MovieDetails = new MovieDetailsDto
                {
                    Hours = 1,
                    Minutes = 46
                }
            },


            // =========================
            // SERIES
            // =========================

            new CreateMediaDto
            {
                Title = "Dark",
                Description = "A german time travel mystery series.",
                Type = MediaType.Series,
                Year = "2017",
                OverallRating = 9,
                Creator = "Netflix",
                Tags = "Mystery, Time Travel",

                SeriesDetails = new SeriesDetailDto
                {
                    Seasons =
                    [
                        new SeasonDto
                        {
                            SeasonNumber = 1,
                            Episodes =
                            [
                                new EpisodeDto
                                {
                                    EpisodeNumber = 1,
                                    Minutes = 52,
                                    Seconds = 10
                                },
                                new EpisodeDto
                                {
                                    EpisodeNumber = 2,
                                    Minutes = 54,
                                    Seconds = 20
                                }
                            ]
                        },

                        new SeasonDto
                        {
                            SeasonNumber = 2,
                            Episodes =
                            [
                                new EpisodeDto
                                {
                                    EpisodeNumber = 1,
                                    Minutes = 55
                                },
                                new EpisodeDto
                                {
                                    EpisodeNumber = 2,
                                    Minutes = 60
                                }
                            ]
                        }
                    ]
                }
            },


            new CreateMediaDto
            {
                Title = "Breaking Bad",
                Description = "A chemistry teacher becomes a drug producer.",
                Type = MediaType.Series,
                Year = "2008",
                OverallRating = 9.5,
                Creator = "AMC",
                Tags = "Crime, Drama",

                SeriesDetails = new SeriesDetailDto
                {
                    Seasons =
                    [
                        new SeasonDto
                        {
                            SeasonNumber = 1,
                            Episodes =
                            [
                                new EpisodeDto
                                {
                                    EpisodeNumber = 1
                                },
                                new EpisodeDto
                                {
                                    EpisodeNumber = 2
                                },
                                new EpisodeDto
                                {
                                    EpisodeNumber = 3
                                }
                            ]
                        }
                    ]
                }
            },


            new CreateMediaDto
            {
                Title = "Attack on Titan",
                Description = "Humans fight against giant creatures.",
                Type = MediaType.Series,
                SubType = MediaSubType.Manga,
                Year = "2013",
                OverallRating = 9.1,
                Creator = "Hajime Isayama",
                Tags = "Anime, Action",

                SeriesDetails = new SeriesDetailDto
                {
                    Seasons =
                    [
                        new SeasonDto
                        {
                            SeasonNumber = 1,
                            Episodes =
                            [
                                new EpisodeDto
                                {
                                    EpisodeNumber = 1,
                                    Minutes = 24
                                },
                                new EpisodeDto
                                {
                                    EpisodeNumber = 2,
                                    Minutes = 24
                                }
                            ]
                        }
                    ]
                }
            },


            // =========================
            // BOOKS
            // =========================

            new CreateMediaDto
            {
                Title = "Clean Code",
                Description = "A book about software craftsmanship.",
                Type = MediaType.Book,
                Year = "2008",
                OverallRating = 8.5,
                Creator = "Robert C. Martin",
                Tags = "Programming",

                BookDetails = new BookDetailsDto
                {
                    Chapters =
                    [
                        new ChapterDto
                        {
                            ChapterNumber = 1,
                            Pages = 20
                        },
                        new ChapterDto
                        {
                            ChapterNumber = 2,
                            Pages = 25
                        }
                    ]
                }
            },


            new CreateMediaDto
            {
                Title = "One Piece Volume 1",
                Description = "The beginning of Luffy's adventure.",
                Type = MediaType.Book,
                SubType = MediaSubType.Comic,
                Year = "1997",
                OverallRating = 9,
                Creator = "Eiichiro Oda",
                Tags = "Manga, Adventure",

                BookDetails = new BookDetailsDto
                {
                    Chapters =
                    [
                        new ChapterDto
                        {
                            ChapterNumber = 1,
                            Pages = 17
                        },
                        new ChapterDto
                        {
                            ChapterNumber = 2,
                            Pages = 19
                        }
                    ]
                }
            },


            new CreateMediaDto
            {
                Title = "Harry Potter and the Philosopher's Stone",
                Description = "A young wizard discovers his magical heritage.",
                Type = MediaType.Book,
                Year = "1997",
                OverallRating = 8.7,
                Creator = "J.K. Rowling",
                Tags = "Fantasy",

                BookDetails = new BookDetailsDto
                {
                    Chapters =
                    [
                        new ChapterDto
                        {
                            ChapterNumber = 1,
                            Pages = 15
                        },
                        new ChapterDto
                        {
                            ChapterNumber = 2,
                            Pages = 18
                        },
                        new ChapterDto
                        {
                            ChapterNumber = 3,
                            Pages = 20
                        }
                    ]
                }
            }
        };
    }
}