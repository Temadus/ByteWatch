using ByteWatch.Api.Entities;
using ByteWatch.Api.Entities.Movie;
using ByteWatch.Api.Entities.Series;
using ByteWatch.Api.Entities.Book;
using ByteWatch.Api.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ByteWatch.Api.Database;

public class ByteWatchDbContext : IdentityDbContext<ApplicationUser>
{
    public ByteWatchDbContext(
        DbContextOptions<ByteWatchDbContext> options)
        : base(options)
    {
        
    }

    #region Media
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
    #endregion
    public DbSet<UserMediaEntity> UserMedia =>
        Set<UserMediaEntity>();
    public DbSet<UserMediaEpisodeEntity> UserMediaEpisodes =>
        Set<UserMediaEpisodeEntity>();

    public DbSet<FriendRequestEntity> FriendRequests =>
        Set<FriendRequestEntity>();

    public DbSet<FriendConnectionEntity> FriendConnections =>
        Set<FriendConnectionEntity>();

    public DbSet<RefreshTokenSession> RefreshTokenSessions =>
        Set<RefreshTokenSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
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

        #region UserMedia

        modelBuilder.Entity<UserMediaEntity>()
            .HasOne(x => x.User)
            .WithMany(x => x.UserMedias)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserMediaEntity>()
            .HasOne(x => x.Media)
            .WithMany(x => x.UserMedias)
            .HasForeignKey(x => x.MediaId)
            .OnDelete(DeleteBehavior.Cascade);

        #region UserMedia Progress

        modelBuilder.Entity<UserMediaEntity>()
            .HasOne(x => x.Progress)
            .WithOne(x => x.UserMedia)
            .HasForeignKey<UserMediaProgressEntity>(x => x.UserMediaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserMediaEpisodeEntity>()
            .HasOne(x => x.Progress)
            .WithMany(x => x.Episodes)
            .HasForeignKey(x => x.ProgressId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserMediaChapterEntity>()
            .HasOne(x => x.Progress)
            .WithMany(x => x.Chapters)
            .HasForeignKey(x => x.ProgressId)
            .OnDelete(DeleteBehavior.Cascade);
        #endregion
        #endregion

        #region Friends

        modelBuilder.Entity<FriendRequestEntity>()
            .HasOne(x => x.Sender)
            .WithMany(x => x.SentFriendRequests)
            .HasForeignKey(x => x.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FriendRequestEntity>()
            .HasOne(x => x.Receiver)
            .WithMany(x => x.ReceivedFriendRequests)
            .HasForeignKey(x => x.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);


        modelBuilder.Entity<FriendConnectionEntity>()
            .HasOne(x => x.UserA)
            .WithMany()
            .HasForeignKey(x => x.UserAId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FriendConnectionEntity>()
            .HasOne(x => x.UserB)
            .WithMany()
            .HasForeignKey(x => x.UserBId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FriendConnectionEntity>()
            .HasIndex(x => new
            {
                x.UserAId,
                x.UserBId
            })
            .IsUnique();
        #endregion

        #region RefreshTokenSession

        modelBuilder.Entity<RefreshTokenSession>()
            .HasOne(x => x.User)
            .WithMany(x => x.RefreshSessions)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RefreshTokenSession>()
            .HasIndex(x => x.RefreshToken)
                .IsUnique();

        modelBuilder.Entity<RefreshTokenSession>()
            .Property(x => x.DeviceName)
            .IsRequired();
        #endregion
    }
}