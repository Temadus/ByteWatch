using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ByteWatch.Shared.DTOs;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Data;

public class ApiMediaDataSource : IMediaDataSource
{
    private readonly HttpClient _httpClient;

    private const string ApiUrl = "http://localhost:5214/api/media";

    public ApiMediaDataSource(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromSeconds(5);
    }

    public async Task<List<MediaDto>> GetAllMediaAsync()
    {
        Console.WriteLine("API Request started");

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters =
            {
                new JsonStringEnumConverter()
            }
        };

        var mediaDtos = await _httpClient
            .GetFromJsonAsync<List<MediaDto>>(ApiUrl, options);
        
        Console.WriteLine(
            $"API Answer arrived: {mediaDtos?.Count ?? 0} Media");

        if (mediaDtos == null)
            return new List<MediaDto>();
    
        foreach(var media in mediaDtos)
        {
            System.Diagnostics.Debug.WriteLine($"{media.Id} | {media.Title} | {media.PosterUrl}");
        }

        return mediaDtos;
    }

    public Task<MediaDto?> GetMediaDataByIdAsync(string id)
    {
        throw new NotImplementedException();
    }
}