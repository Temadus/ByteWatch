using ByteWatch.Api.Database;
using ByteWatch.Api.Entities;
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

    public MediaDto Create(MediaDto media)
    {
        // test if ID was alreade created
        if (string.IsNullOrWhiteSpace(media.Id))
        {
            do
            {
                media.Id = Guid.NewGuid().ToString();
            } while (_context.Media.Any(x => x.Id == media.Id));
        }
        else
        {
            // Id was given
            var existing = _context.Media
                .FirstOrDefault(x => x.Id == media.Id);
            
            if (existing != null)
            {
                throw new InvalidOperationException($"Meida with ID '{media.Id}' already exists");
            }
        }

        var entity = new MediaEntity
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

        _context.Media.Add(entity);
        _context.SaveChanges();
        return media;
    }
    public bool Update(string id, MediaDto media)
    {
        var existing = _context.Media
            .FirstOrDefault(x => x.Id == id);

        if (existing == null)
            return false;

        existing.Title = media.Title;
        existing.Subtitle = media.Subtitle;
        existing.Type = media.Type;
        existing.Year = media.Year;
        existing.PosterUrl = media.PosterUrl;
        existing.RatingText = media.RatingText;
        existing.Progress = media.Progress;
        existing.ProgressText = media.ProgressText;
        existing.Description = media.Description;

        _context.SaveChanges();
        return true;
    }
    public bool UpdateProperty(string id, string property, string value)
    {
        var media = _context.Media
            .FirstOrDefault(x => x.Id == id);

        if (media == null)
            return false;

        var propertyInfo = typeof(MediaEntity)
            .GetProperty(property);

        if (propertyInfo == null)
            return false;

        try
        {
            var convertedValue = Convert.ChangeType(value, propertyInfo.PropertyType);

            propertyInfo.SetValue(media, convertedValue);

            _context.SaveChanges();

            return true;
        }
        catch
        {
            return false;
        }
    }
    public bool Delete(string id)
    {
        var media = _context.Media
            .FirstOrDefault(x => x.Id == id);

        if (media == null)
            return false;
        
        _context.Media.Remove(media);
        _context.SaveChanges();
        return true;
    }
}
