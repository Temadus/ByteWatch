namespace ByteWatch.App.Services.Initialization;

public class SettingsStartupTask : IInitializationTask
{
    public async Task InitializeAsync()
    {
        // later load settings
        await Task.CompletedTask;
    }
}