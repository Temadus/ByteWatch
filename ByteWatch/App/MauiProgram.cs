using ByteWatch.App.Data;
using ByteWatch.App.Services;
using ByteWatch.App.Services.Initialization;
using ByteWatch.App.ViewModels;
using ByteWatch.App.Views;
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

		builder.Services.AddSingleton<IMediaDataSource, SampleMediaDataSource>();
		builder.Services.AddSingleton<MediaService>();

		builder.Services.AddSingleton<StartupService>();
		builder.Services.AddSingleton<IInitializationTask, MediaInitializationTask>();
		
		builder.Services.AddSingleton<MovieViewModel>();

		builder.Services.AddTransient<Views.Home.HomePage>();
		builder.Services.AddTransient<Views.Movies.MoviesPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
