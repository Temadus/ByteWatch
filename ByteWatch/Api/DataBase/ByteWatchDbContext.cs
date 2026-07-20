using ByteWatch.Api.Entities;
using ByteWatch.Api.Entities.Movie;
using ByteWatch.Api.Entities.Series;
using ByteWatch.Api.Entities.Book;
using Microsoft.EntityFrameworkCore;

namespace ByteWatch.Api.Database;

public class ByteWatchDbContext : DbContext
{
    public ByteWatchDbContext(
        DbContextOptions<ByteWatchDbContext> options)
        : base(options)
    {
        
    }

    public DbSet<MediaEntity> Media =>
        Set<MediaEntity>();

    public DbSet<MovieDetailsEntity> MovieDetails =>
        Set<MovieDetailsEntity>();

    public DbSet<SeriesDetailsEntity> SeriesDetails =>
        Set<SeriesDetailsEntity>();
    
    public DbSet<SeasonEntity> Seasons =>
        Set<SeasonEntity>();

    public DbSet<EpisodeEntity> Episodes =>
        Set<EpisodeEntity>();

    public DbSet<BookDetailsEntity> BookDetails =>
        Set<BookDetailsEntity>();

    public DbSet<ChapterEntity> Chapters =>
        Set<ChapterEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        #region Movie
        modelBuilder.Entity<MovieDetailsEntity>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<MovieDetailsEntity>()
            .HasOne(x => x.Media)
            .WithOne(x => x.MovieDetails)
            .HasForeignKey<MovieDetailsEntity>(x => x.Id)
            .OnDelete(DeleteBehavior.Cascade);
        #endregion
        #region Series
        modelBuilder.Entity<SeriesDetailsEntity>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<SeriesDetailsEntity>()
            .HasOne(x => x.Media)
            .WithOne(x => x.SeriesDetails)
            .HasForeignKey<SeriesDetailsEntity>(x => x.Id)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SeasonEntity>()
            .HasOne(x => x.Series)
            .WithMany(x => x.Seasons)
            .HasForeignKey(x => x.SeriesMediaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<EpisodeEntity>()
            .HasOne(x => x.Season)
            .WithMany(x => x.Episodes)
            .HasForeignKey(x => x.SeasonId)
            .OnDelete(DeleteBehavior.Cascade);
        #endregion
        #region Book
        modelBuilder.Entity<BookDetailsEntity>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<BookDetailsEntity>()
            .HasOne(x => x.Media)
            .WithOne(x => x.BookDetails)
            .HasForeignKey<BookDetailsEntity>(x => x.Id)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ChapterEntity>()
            .HasOne(x => x.Book)
            .WithMany(x => x.Chapters)
            .HasForeignKey(x => x.BookMediaId)
            .OnDelete(DeleteBehavior.Cascade);
        #endregion

        base.OnModelCreating(modelBuilder);
    }
}