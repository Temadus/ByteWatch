using System.Net.Http.Json;
using ByteWatch.App.Configuration;
using ByteWatch.Shared.DTOs.Auth;
using ByteWatch.Shared.DTOs.Responses;

namespace ByteWatch.App.Services.Authentication;

public class AuthService
{
    #region Dependency injection
    private readonly HttpClient _httpClient;
    private readonly TokenStorage _tokenStorage;
    private readonly AuthenticationState _state;
    private readonly ApiSettings _apiSettings;
    private readonly UserMediaService _userMediaService;

    public AuthService(IHttpClientFactory httpClientFactory, TokenStorage tokenStorage, AuthenticationState state, ApiSettings apiSettings, UserMediaService userMediaService)
    {
        _httpClient = httpClientFactory.CreateClient("ApiClient");
        _tokenStorage = tokenStorage;
        _state = state;
        _apiSettings = apiSettings;
        _userMediaService = userMediaService;
    }
    #endregion

    public async Task InitializeAsync()
    {
        var refreshToken =
            await _tokenStorage.GetRefreshTokenAsync();
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return;
        }

        var success = await RefreshAsync(refreshToken);
        if (!success)
        {
            _tokenStorage.Clear();
            _state.Logout();
        }
    }

    public async Task<RegisterResponseDto?> RegisterAsync(RegisterDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync($"{_apiSettings.Auth}/register", dto);
        return await response.Content.ReadFromJsonAsync<RegisterResponseDto>();
    }
    
    public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
    {
        dto.DeviceName = DeviceInfo.Name;
        dto.Platform = DeviceInfo.Platform.ToString();

        var response = await _httpClient.PostAsJsonAsync($"{_apiSettings.Auth}/login", dto);
        var result = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        if (result == null)
            return null;
        
        if (result?.Success != true ||
            result.Tokens == null ||
            result.User == null)
            return result;
        
        await _tokenStorage.SaveTokensAsync(result.Tokens!);
        _state.SetUser(result.User!);

        await _userMediaService.InitializeAsync();

        return result;
    }

    public async Task LogoutAsync()
    {
        var refreshToken = await _tokenStorage.GetRefreshTokenAsync();
        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            await _httpClient.PostAsJsonAsync($"{_apiSettings.Auth}/logout", new LogoutDto
            {
                RefreshToken = refreshToken
            });
        }

        _tokenStorage.Clear();
        _userMediaService.Clear();
        _state.Logout();
    }


    public async Task<bool> RefreshAsync(string token)
    {
        var response =
            await _httpClient.PostAsJsonAsync($"{_apiSettings.Auth}/refresh", new RefreshTokenDto
            {
                RefreshToken = token
            });
        
        if (!response.IsSuccessStatusCode)
        {
            _tokenStorage.Clear();
            return false;
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        if (result?.Success != true ||
            result.Tokens == null ||
            result.User == null)
        {
            _tokenStorage.Clear();
            _state.Logout();
            return false;
        }
            
        await _tokenStorage.SaveTokensAsync(result!.Tokens!);
        _state.SetUser(result.User!);
        
        await _userMediaService.InitializeAsync();

        return true;
    }

    public async Task<bool> LoadCurrentUserAsync()
    {
        var response = await _httpClient.GetAsync($"{_apiSettings.Auth}/me");
        if (!response.IsSuccessStatusCode)
            return false;
        
        var user = await response.Content.ReadFromJsonAsync<UserResponseDto>();
        if (user == null)
            return false;

        _state.SetUser(user);
        return true;
    }
}