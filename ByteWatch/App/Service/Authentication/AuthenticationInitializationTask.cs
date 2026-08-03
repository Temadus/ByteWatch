using ByteWatch.App.Services.Initialization;

namespace ByteWatch.App.Services.Authentication;

public class AuthenticationInitializationTask : IInitializationTask
{
    #region Dependency injection
    private readonly AuthService _authService;
    public AuthenticationInitializationTask(AuthService authService)
    {
        _authService = authService;
    }
    #endregion

    public async Task InitializeAsync()
    {
        await _authService.InitializeAsync();
    }
}