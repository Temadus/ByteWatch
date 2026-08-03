using System.Globalization;
using ByteWatch.Shared.DTOs.Responses;

namespace ByteWatch.App.Services.Authentication;

public class TokenStorage
{
    private const string AccessTokenKey = "access_token";
    private const string RefreshTokenKey = "refresh_token";

    private const string AccessExpiryKey = "Access_token_expiry";
    private const string RefreshExpiryKey = "refresh_token_expiry";

    public async Task SaveTokensAsync(AuthTokensResponseDto tokens)
    {
        await SecureStorage.SetAsync(AccessTokenKey, tokens.AccessToken);
        await SecureStorage.SetAsync(RefreshTokenKey, tokens.RefreshToken);

        await SecureStorage.SetAsync(AccessExpiryKey, tokens.AccessTokenExpiresAt.ToString("O", CultureInfo.InvariantCulture));
        await SecureStorage.SetAsync(RefreshExpiryKey, tokens.RefreshTokenExpiresAt.ToString("O", CultureInfo.InvariantCulture));
    }

    public Task<string?> GetAccessTokenAsync()
    {
        return SecureStorage.GetAsync(AccessTokenKey);
    }

    public Task<string?> GetRefreshTokenAsync()
    {
        return SecureStorage.GetAsync(RefreshTokenKey);
    }

    public async Task<DateTime?> GetAccessTokenExpiryAsync()
    {
        var value = await SecureStorage.GetAsync(AccessExpiryKey);

        if (DateTime.TryParse(
            value,
            null,
            DateTimeStyles.RoundtripKind,
            out var date
        ))
        {
            return date;
        }

        return null;
    }

    public async Task<DateTime?> GetRefreshTokenExpiryAsync()
    {
        var value = await SecureStorage.GetAsync(RefreshExpiryKey);

        if (DateTime.TryParse(
            value,
            null,
            DateTimeStyles.RoundtripKind,
            out var date
        ))
        {
            return date;
        }

        return null;
    }

    public void Clear()
    {
        SecureStorage.Remove(AccessTokenKey);
        SecureStorage.Remove(RefreshTokenKey);
        SecureStorage.Remove(AccessExpiryKey);
        SecureStorage.Remove(RefreshExpiryKey);
    }

    public async Task DebugTokensAsync()
    {
        var access = await GetAccessTokenAsync();
        var refresh = await GetRefreshTokenAsync();

        var accessExpiry = await GetAccessTokenExpiryAsync();
        var refreshExpiry = await GetRefreshTokenExpiryAsync();

        Console.WriteLine("===== TOKEN DEBUG =====");
        Console.WriteLine($"Access Token vorhanden: {!string.IsNullOrEmpty(access)}");
        Console.WriteLine($"Refresh Token vorhanden: {!string.IsNullOrEmpty(refresh)}");
        Console.WriteLine($"Access läuft ab: {accessExpiry}");
        Console.WriteLine($"Refresh läuft ab: {refreshExpiry}");
        Console.WriteLine("=======================");
    }
}