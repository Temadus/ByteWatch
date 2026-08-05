using ByteWatch.App.Configuration;
using ByteWatch.App.Data;
using ByteWatch.App.Interfaces.Data;
using ByteWatch.App.Interfaces.Navigation;
using ByteWatch.App.Services;
using ByteWatch.App.Services.Authentication;
using ByteWatch.App.Services.Initialization;
using ByteWatch.App.Services.Navigation;
using ByteWatch.App.Services.UI;
using ByteWatch.App.ViewModels;
using ByteWatch.App.ViewModels.Authentication;
using ByteWatch.App.Views.Media.Detail.Sections;
using Microsoft.Extensions.Logging;

namespace ByteWatch.App;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();

		builder.Services.AddSingleton<ApiSettings>();
		
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");

			});

		builder.Services.AddSingleton<AppShell>();
		builder.Services.AddSingleton<App>();

		#region Data / Model
		builder.Services.AddTransient<AuthHttpHandler>();

		builder.Services.AddHttpClient("AuthClient");
		builder.Services.AddHttpClient("ApiClient").AddHttpMessageHandler<AuthHttpHandler>();
		
		builder.Services.AddSingleton<IMediaDataSource, ApiMediaDataSource>();
		builder.Services.AddSingleton<IUserMediaDataSource, ApiUserMediaDataSource>();
		builder.Services.AddSingleton<UISettings>();
		#endregion 

		#region Services
		builder.Services.AddSingleton<MediaService>();
		builder.Services.AddSingleton<UserMediaService>();

		builder.Services.AddSingleton<INavigationService, NavigationService>();

		#region Authentication
		builder.Services.AddSingleton<TokenStorage>();
		builder.Services.AddSingleton<AuthenticationState>();
		builder.Services.AddSingleton<TokenRefreshService>();
		builder.Services.AddSingleton<AuthService>();
		#endregion 

		#region Initialization
		builder.Services.AddSingleton<StartupService>();
		builder.Services.AddSingleton<StartupStatusService>();

		builder.Services.AddSingleton<IInitializationTask, DeviceInitializationTask>();
		builder.Services.AddSingleton<IInitializationTask, NavigationInitializationTask>();
		builder.Services.AddSingleton<IInitializationTask, AuthenticationInitializationTask>();
		builder.Services.AddSingleton<IInitializationTask, AuthenticationNavigationTask>();
		builder.Services.AddSingleton<IInitializationTask, MediaInitializationTask>();
		#endregion	
		#endregion

		#region ViewModel
		builder.Services.AddSingleton<MovieViewModel>();
		builder.Services.AddTransient<MediaDetailViewModel>();

		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<SettingsViewModel>();
		#endregion

		#region Views
		builder.Services.AddSingleton<Views.LoadingPage>();
		builder.Services.AddTransient<Views.Authentication.LoginPage>();
		builder.Services.AddTransient<Views.Home.HomePage>();
		builder.Services.AddTransient<Views.Movies.MoviesPage>();
		#endregion

		#region Sections
		builder.Services.AddTransient<MediaHeaderSection>();
		#endregion

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
