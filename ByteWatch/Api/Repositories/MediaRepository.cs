using ByteWatch.Api.Database;
using ByteWatch.Api.Entities;
using ByteWatch.Api.Interfaces.Media;
using Microsoft.EntityFrameworkCore;

namespace ByteWatch.Api.Repositories;

public class MediaRepository : IMediaRepository
{
    private readonly ByteWatchDbContext _context;

    public MediaRepository(ByteWatchDbContext context)
    {
        _context = context;
    }

    public async Task<List<MediaEntity>> GetAllAsync()
    {
        return await _context.Media
            .Include(x => x.MovieDetails)

            .Include(x => x.SeriesDetails)
                .ThenInclude(x => x.Seasons)
                    .ThenInclude(x => x.Episodes)

            .Include(x => x.BookDetails)
                .ThenInclude(x => x.Chapters)
                
            .ToListAsync();
    }
    public async Task<MediaEntity?> GetByIdAsync(string id)
    {
        return await _context.Media
            .Include(x => x.MovieDetails)

            .Include(x => x.SeriesDetails)
                .ThenInclude(x => x.Seasons)
                    .ThenInclude(x => x.Episodes)

            .Include(x => x.BookDetails)
                .ThenInclude(x => x.Chapters)

            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<MediaEntity> CreateAsync(MediaEntity media)
    {
        // test if ID was alreade created
        if (string.IsNullOrWhiteSpace(media.Id))
        {
            do
            {
                media.Id = Guid.NewGuid().ToString();
            } while (await _context.Media.AnyAsync(x => x.Id == media.Id));
        }
        else
        {
            // Id was given
            var existing = await _context.Media
                .FirstOrDefaultAsync(x => x.Id == media.Id);
            
            if (existing != null)
            {
                throw new InvalidOperationException($"Media with ID '{media.Id}' already exists");
            }
        }

        await _context.Media.AddAsync(media);
        await _context.SaveChangesAsync();

        return media;
    }
    public async Task<bool> UpdateAsync(string id, MediaEntity media)
    {
        var existing = await _context.Media
            .FirstOrDefaultAsync(x => x.Id == id);

        if (existing == null)
            return false;

        existing.Title = media.Title;
        existing.Description = media.Description;
        existing.Type = media.Type;
        existing.Year = media.Year;
        existing.PosterUrl = media.PosterUrl;
        existing.OverallRating = media.OverallRating;
        existing.Creator = media.Creator;
        existing.Tags = media.Tags;

        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<bool> DeleteAsync(string id)
    {
        var media = await _context.Media
            .FirstOrDefaultAsync(x => x.Id == id);

        if (media == null)
            return false;
        
        _context.Media.Remove(media);
        await _context.SaveChangesAsync();
        return true;
    }
}