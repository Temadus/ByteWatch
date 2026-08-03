using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ByteWatch.App.Configuration;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.Data;

public class ApiMediaDataSource : IMediaDataSource
{
    #region Dependency injection
    private readonly HttpClient _httpClient;
    private readonly ApiSettings _apiSettings;

    // API URL device dependet
    private string ApiUrl => $"{_apiSettings.Media}";

    // local jsonserializeriptions variable
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new JsonStringEnumConverter()
        }
    };

    public ApiMediaDataSource(IHttpClientFactory httpClientFactory, ApiSettings apiSettings)
    {
        _httpClient = httpClientFactory.CreateClient("ApiClient");
        _httpClient.Timeout = TimeSpan.FromSeconds(5);

        _apiSettings = apiSettings;
    }
    #endregion

    // Using API controllers for data
    public async Task<List<MediaDto>> GetAllMediaAsync()
    {
        var mediaDtos = await _httpClient
            .GetFromJsonAsync<List<MediaDto>>(ApiUrl, _jsonOptions);

        return mediaDtos ?? new List<MediaDto>();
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