namespace ByteWatch.Api.Database;

public static class DbInitializer
{
    public static void Initialize(ByteWatchDbContext db)
    {
        var invalidMedia = db.Media
            .Where(x => string.IsNullOrWhiteSpace(x.Id))
            .ToList();

        db.Media.RemoveRange(invalidMedia);

        db.SaveChanges();
    }
}
