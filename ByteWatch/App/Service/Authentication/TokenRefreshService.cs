using System.Net.Http.Json;
using ByteWatch.App.Configuration;
using ByteWatch.Shared.DTOs.Auth;
using ByteWatch.Shared.DTOs.Responses;

namespace ByteWatch.App.Services.Authentication;

public class TokenRefreshService
{
    #region Dependency injection
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly TokenStorage _tokenStorage;
    private readonly AuthenticationState _state;
    private readonly ApiSettings _apiSettings;

    public TokenRefreshService(IHttpClientFactory httpClientFactory, TokenStorage tokenStorage, AuthenticationState state, ApiSettings apiSettings)
    {
        _httpClientFactory = httpClientFactory;
        _tokenStorage = tokenStorage;
        _state = state;
        _apiSettings = apiSettings;
    }
    #endregion 

    public async Task<bool> RefreshAsync()
    {
        var refreshToken = await _tokenStorage.GetRefreshTokenAsync();
        if (string.IsNullOrWhiteSpace(refreshToken))
            return false;

        var client = _httpClientFactory.CreateClient("AuthClient");
        var response = await client.PostAsJsonAsync($"{_apiSettings.Auth}/refresh", new RefreshTokenDto
        {
            RefreshToken = refreshToken
        });
        if (!response.IsSuccessStatusCode)
        {
            _tokenStorage.Clear();
            _state.Logout();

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

        await _tokenStorage.SaveTokensAsync(result.Tokens);
        _state.SetUser(result.User);
        return true;
    }
}