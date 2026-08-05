using System.Windows.Input;
using ByteWatch.App.Interfaces.Navigation;
using ByteWatch.App.Services.Authentication;

namespace ByteWatch.App.ViewModels.Authentication;

public class LoginViewModel
{
    #region Dependency injection / Properties
    private readonly AuthService _authService;
    private readonly INavigationService _navigation;

    public string Login { get; set; } = "";
    public string Password { get; set; } = "";

    public string ErrorMessage { get; private set; } = "";
    public ICommand LoginCommand { get; }

    public LoginViewModel(AuthService authService, INavigationService navigation)
    {
        _authService = authService;
        _navigation = navigation;
        LoginCommand = new Command(async () => await LoginAsync());
    }
    #endregion

    private async Task LoginAsync()
    {
        var result = await _authService.LoginAsync(new Shared.DTOs.Auth.LoginDto
        {
            Login = Login,
            Password = Password
        });
        
        if (result == null)
        {
           ErrorMessage = "Server error";
           return; 
        }
        if (!result.Success)
        {
            ErrorMessage = result.Message;
            return;
        }

        await _navigation.ShowMainAppAsync();
    }
}