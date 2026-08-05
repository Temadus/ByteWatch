using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ByteWatch.App.Configuration;
using ByteWatch.App.Interfaces.Data;
using ByteWatch.Shared.DTOs.UserMedia;

namespace ByteWatch.App.Data;

public class ApiUserMediaDataSource : IUserMediaDataSource
{
    #region Dependency injection
    private readonly HttpClient _httpClient;
    private readonly ApiSettings _apiSettings;

    private string ApiUrl => $"{_apiSettings.UserMedia}";

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new JsonStringEnumConverter()
        }
    };

    public ApiUserMediaDataSource(IHttpClientFactory httpClientFactory, ApiSettings apiSettings)
    {
        _httpClient = httpClientFactory.CreateClient("ApiClient");
        _httpClient.Timeout = TimeSpan.FromSeconds(5);

        _apiSettings = apiSettings;
    }
    #endregion

    public async Task<List<UserMediaDto>> GetUserMediaAsync()
    {
        var userMedia =
            await _httpClient.GetFromJsonAsync<List<UserMediaDto>>(ApiUrl, _jsonOptions);

        return userMedia ?? new List<UserMediaDto>();
    }

    public async Task<UserMediaDto?> GetUserMediaByIdAsync(string id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<UserMediaDto>($"{ApiUrl}/{id}", _jsonOptions);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<UserMediaDto?> AddUserMediaAsync(CreateUserMediaDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync(ApiUrl, dto);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<UserMediaDto>(_jsonOptions);
    }

    public async Task<UserMediaDto?> UpdateUserMediaAsync(string id, UpdateUserMediaDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"{ApiUrl}/{id}", dto);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<UserMediaDto>(_jsonOptions);
    }

    public async Task<bool> RemoveUserMediaAsync(string id)
    {
        var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}");

        return response.IsSuccessStatusCode; 
    }
}