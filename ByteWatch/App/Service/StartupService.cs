using ByteWatch.App.Services.Initialization;

namespace ByteWatch.App.Services;

public class StartupService
{
    #region Dependency injection
    private readonly IEnumerable<IInitializationTask> _tasks;
    private readonly StartupStatusService _status;

    public StartupService(IEnumerable<IInitializationTask> tasks, StartupStatusService status)
    {
        _tasks = tasks;
        _status = status;
    }
    #endregion

    public async Task InitializeAsync()
    {
        foreach (var task in _tasks)
        {
            _status.SetStatus(
                $"Initialize {task.GetType().Name.Replace("InitializationTask", "")}..."
            );

            await task.InitializeAsync();
        }

        _status.SetStatus("Done");
    }
}