using ByteWatch.Api.Database;
using ByteWatch.Api.Entities;
using ByteWatch.Api.Interfaces.Media;
using Microsoft.AspNetCore.Http.HttpResults;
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

            .Include(x => x.MovieDetails)

            .Include(x => x.SeriesDetails)
                .ThenInclude(x => x.Seasons)
                    .ThenInclude(x => x.Episodes)

            .Include(x => x.BookDetails)
                .ThenInclude(x => x.Chapters)

            .FirstOrDefaultAsync(x => x.Id == id);

        if (existing == null)
            return false;

        // General media data
        existing.Title = media.Title;
        existing.Description = media.Description;
        existing.Type = media.Type;
        existing.SubType = media.SubType;
        existing.Year = media.Year;
        existing.PosterUrl = media.PosterUrl;
        existing.OverallRating = media.OverallRating;
        existing.Creator = media.Creator;
        existing.Tags = media.Tags;

        // ================================
        //              Movie
        // ================================
        if (media.MovieDetails != null)
        {
            if (existing.MovieDetails == null)
            {
                existing.MovieDetails = media.MovieDetails;
            }
            else
            {
                existing.MovieDetails.Hours = media.MovieDetails.Hours;
                existing.MovieDetails.Minutes = media.MovieDetails.Minutes;
                existing.MovieDetails.Seconds = media.MovieDetails.Seconds;
            }
        }
        // ================================
        //              Series
        // ================================
        if (media.SeriesDetails != null)
        {
            if (existing.SeriesDetails == null)
            {
                existing.SeriesDetails = media.SeriesDetails;
            }
            else
            {
                var existingSeasons = existing.SeriesDetails.Seasons;
                var incomingSeasons = media.SeriesDetails.Seasons;

                // Seasons
                foreach (var incomingSeason in incomingSeasons)
                {
                    var existingSeason = existingSeasons
                        .FirstOrDefault(x =>
                            x.Id == incomingSeason.Id);
                    
                    if (existingSeason == null)
                    {
                        existingSeasons.Add(incomingSeason);
                        continue;
                    }

                    existingSeason.SeasonNumber = incomingSeason.SeasonNumber;

                    // Episodes
                    foreach (var incomingEpisode in incomingSeason.Episodes)
                    {
                        var existingEpisode = existingSeason.Episodes
                            .FirstOrDefault(x =>
                                x.Id == incomingEpisode.Id);

                        if (existingEpisode == null)
                        {
                            existingSeason.Episodes.Add(incomingEpisode);
                            continue;
                        }

                        existingEpisode.EpisodeNumber = incomingEpisode.EpisodeNumber;
                        existingEpisode.Minutes = incomingEpisode.Minutes;
                        existingEpisode.Seconds = incomingEpisode.Seconds;
                    }

                    var incomingEpisodeIds = incomingSeason.Episodes
                        .Select(x => x.Id)
                        .ToHashSet();

                    var episodeToRemove = existingSeason.Episodes
                        .Where(x => !incomingEpisodeIds.Contains(x.Id))
                        .ToList();
                    
                    foreach (var episode in episodeToRemove)
                    {
                        _context.Episodes.Remove(episode);
                    }
                }
                var incomingSeasonIds = incomingSeasons
                    .Select(x => x.Id)
                    .ToHashSet();

                var seasonsToRemove = existingSeasons
                    .Where(x => !incomingSeasonIds.Contains(x.Id))
                    .ToList();

                foreach (var season in seasonsToRemove)
                {
                    _context.Seasons.Remove(season);
                }
            }
        }
        // ================================
        //              Book
        // ================================
        if (media.BookDetails != null)
        {
            if (existing.BookDetails != null)
            {
                _context.BookDetails.Remove(existing.BookDetails);
            }

            existing.BookDetails = media.BookDetails;
        }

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