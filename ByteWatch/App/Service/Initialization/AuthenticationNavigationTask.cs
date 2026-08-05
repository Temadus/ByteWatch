using ByteWatch.App.Interfaces.Navigation;
using ByteWatch.App.Services.Authentication;

namespace ByteWatch.App.Services.Initialization;

public class AuthenticationNavigationTask : IInitializationTask
{
    #region Dependency injection
    private readonly AuthenticationState _state;
    private readonly INavigationService _navigation;
    public AuthenticationNavigationTask(AuthenticationState state, INavigationService navigation)
    {
        _state = state;
        _navigation = navigation;
    }
    #endregion

    public async Task InitializeAsync()
    {
        if (_state.IsAuthenticated)
        {
            await _navigation.ShowMainAppAsync();
        }
        else
        {
            await _navigation.ShowLoginAsync();
        }
    }
}