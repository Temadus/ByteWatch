using ByteWatch.App.Views.Media.Detail;

namespace ByteWatch.App.Services.Initialization;

public class NavigationInitializationTask : IInitializationTask
{
    public Task InitializeAsync()
    {
        RegisterRoutes();

        return Task.CompletedTask;
    }

    private void RegisterRoutes()
    {
        Routing.RegisterRoute(
            nameof(MediaDetailPage),
            typeof(MediaDetailPage)
        );
    }
}