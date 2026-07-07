using ByteWatch.App.Services.Initialization;
using ByteWatch.App.Services.UI;

namespace ByteWatch.App.Services;

public class DeviceInitializationTask : IInitializationTask
{
    private readonly UISettings _uiSettings;

    public DeviceInitializationTask(UISettings uiSettings)
    {
        _uiSettings = uiSettings;
    }

    public async Task InitializeAsync()
    {
        _uiSettings.ConfigureForDevice();

        await Task.CompletedTask;
    }
}