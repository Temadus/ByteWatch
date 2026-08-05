using System.ComponentModel;
using System.Windows.Input;
using ByteWatch.App.Interfaces.Navigation;
using ByteWatch.App.Services.Authentication;

namespace ByteWatch.App.ViewModels;

public class SettingsViewModel : INotifyPropertyChanged
{
    #region Dependency injection
    private readonly AuthenticationState _authenticationState;
    private readonly AuthService _authService;
    private readonly INavigationService _navigation;
    
    public string Username => _authenticationState.User?.UserName ?? "not logged in";
    public string Email => _authenticationState.User?.Email ?? "-";
    public ICommand LogoutCommand { get; }

    public SettingsViewModel(AuthenticationState authenticationState, AuthService authService, INavigationService navigation)
    {
        _authenticationState = authenticationState;
        _authService = authService;
        _navigation = navigation;

        _authenticationState.StateChanged += AuthenticationChanged;

        LogoutCommand = new Command(async () => await LogoutAsync());
    }
    #endregion

    private void AuthenticationChanged()
    {
        OnPropertyChanged(nameof(Username));
        OnPropertyChanged(nameof(Email));
    }

    private async Task LogoutAsync()
    {
        await _authService.LogoutAsync();
        await _navigation.ShowLoginAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}