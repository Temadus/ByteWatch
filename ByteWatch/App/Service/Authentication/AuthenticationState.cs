using ByteWatch.Shared.DTOs.Responses;

namespace ByteWatch.App.Services.Authentication;

public class AuthenticationState
{
    public bool IsAuthenticated { get; private set; }
    public UserResponseDto? User { get; private set; }

    public event Action? StateChanged;

    public void SetUser(UserResponseDto user)
    {
        User = user;
        IsAuthenticated = true;

        StateChanged?.Invoke();
    }

    public void Logout()
    {
        User = null;
        IsAuthenticated = false;

        StateChanged?.Invoke();
    }
}