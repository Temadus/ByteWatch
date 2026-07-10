using ByteWatch.App.Data;
using ByteWatch.App.Services;
using ByteWatch.App.Services.Initialization;
using ByteWatch.App.Services.Navigation;
using ByteWatch.App.Services.UI;
using ByteWatch.App.ViewModels;
using ByteWatch.App.Views.Media.Detail.Sections;
using Microsoft.Extensions.Logging;

namespace ByteWatch.App;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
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
		builder.Services.AddHttpClient();
		builder.Services.AddSingleton<IMediaDataSource, ApiMediaDataSource>();
		builder.Services.AddSingleton<UISettings>();
		#endregion 

		#region Services
		builder.Services.AddSingleton<MediaService>();

		builder.Services.AddSingleton<INavigationService, NavigationService>();

		builder.Services.AddSingleton<StartupService>();
		builder.Services.AddSingleton<IInitializationTask, MediaInitializationTask>();
		builder.Services.AddSingleton<IInitializationTask, DeviceInitializationTask>();
		builder.Services.AddSingleton<IInitializationTask, NavigationInitializationTask>();
		#endregion

		#region ViewModel
		builder.Services.AddSingleton<MovieViewModel>();
		builder.Services.AddTransient<MediaDetailViewModel>();
		#endregion

		#region Views
		builder.Services.AddSingleton<Views.LoadingPage>();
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
