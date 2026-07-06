using ByteWatch.App.Services.Initialization;
using Microsoft.VisualBasic;

namespace ByteWatch.App.Services;

public class StartupService
{
    private readonly IEnumerable<IInitializationTask> _tasks;

    public StartupService(IEnumerable<IInitializationTask> tasks)
    {
        _tasks = tasks;
    }
    public async Task InitializeAsync()
    {
        foreach (var task in _tasks)
        {
            await task.InitializeAsync();
        }
    }
}