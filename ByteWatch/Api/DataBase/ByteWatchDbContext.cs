using ByteWatch.Api.Entities;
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
}