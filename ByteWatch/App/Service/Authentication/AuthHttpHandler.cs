using System.Net.Http.Headers;

namespace ByteWatch.App.Services.Authentication;

public class AuthHttpHandler : DelegatingHandler
{
    #region Dependency injection
    private readonly TokenStorage _tokenStorage;
    private readonly TokenRefreshService _refreshService;
    public AuthHttpHandler(TokenStorage tokenStorage, TokenRefreshService refreshService)
    {
        _tokenStorage = tokenStorage;
        _refreshService = refreshService;
    }
    #endregion

    private static readonly TimeSpan RefreshBuffer = TimeSpan.FromMinutes(1);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var expiry = await _tokenStorage.GetAccessTokenExpiryAsync();
        if (expiry.HasValue && expiry <= DateTime.UtcNow.Add(RefreshBuffer))
        {
            var refreshed = await _refreshService.RefreshAsync();
            if (!refreshed)
                _tokenStorage.Clear();
        }

        var token = await _tokenStorage.GetAccessTokenAsync();
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}