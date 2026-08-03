using ByteWatch.App.ViewModels.Authentication;

namespace ByteWatch.App.Views.Authentication;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}