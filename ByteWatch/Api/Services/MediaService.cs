using ByteWatch.Api.Database;
using ByteWatch.Api.Interfaces;
using ByteWatch.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ByteWatch.Api.Service;

public class MediaService : IMediaService
{
    private readonly ByteWatchDbContext _context;

    public MediaService(ByteWatchDbContext context)
    {
        _context = context;
    }

    public List<MediaDto> GetAll()
    {
        return _context.Media
            .Select(media => new MediaDto
            {
                Id = media.Id,
                Title = media.Title,
                Subtitle = media.Subtitle,
                Type = media.Type,
                Year = media.Year,
                PosterUrl = media.PosterUrl,
                RatingText = media.RatingText,
                Progress = media.Progress,
                ProgressText = media.ProgressText,
                Description = media.Description
            })
            .ToList();
    }

    public MediaDto? GetById(string id)
    {
        var media = _context.Media
            .FirstOrDefault(x => x.Id == id);

        if (media == null)
            return null;
        
        return new MediaDto
        {
            Id = media.Id,
            Title = media.Title,
            Subtitle = media.Subtitle,
            Type = media.Type,
            Year = media.Year,
            PosterUrl = media.PosterUrl,
            RatingText = media.RatingText,
            Progress = media.Progress,
            ProgressText = media.ProgressText,
            Description = media.Description
        };
    }
}
