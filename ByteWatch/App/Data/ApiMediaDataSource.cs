using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Data;

public class ApiMediaDataSource : IMediaDataSource
{
    private readonly HttpClient _httpClient;

    // API URL device dependet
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

    // local jsonserializeriptions variable
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new JsonStringEnumConverter()
        }
    };

    // Dependency injection off HttoClient
    public ApiMediaDataSource(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromSeconds(5);
    }

    // Using API controllers for data
    public async Task<List<MediaDto>> GetAllMediaAsync()
    {
        var mediaDtos = await _httpClient
            .GetFromJsonAsync<List<MediaDto>>(ApiUrl, _jsonOptions);

        if (mediaDtos == null)
            return new List<MediaDto>();

        return mediaDtos;
    }
    public async Task<MediaDto?> GetMediaDataByIdAsync(string id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<MediaDto>(
                $"{ApiUrl}/{id}",
                _jsonOptions
            );
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}