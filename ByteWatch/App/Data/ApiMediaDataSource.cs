using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ByteWatch.Shared.DTOs;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Data;

public class ApiMediaDataSource : IMediaDataSource
{
    private readonly HttpClient _httpClient;

    private string ApiUrl
    {
        get
        {
            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                return "http://10.0.2.2:5214/api/media";
            }

            return "http://localhost:5214/api/media";
        }
    }

    public ApiMediaDataSource(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromSeconds(5);
    }

    public async Task<List<MediaDto>> GetAllMediaAsync()
    {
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

        if (mediaDtos == null)
            return new List<MediaDto>();

        return mediaDtos;
    }

    public Task<MediaDto?> GetMediaDataByIdAsync(string id)
    {
        throw new NotImplementedException();
    }
}