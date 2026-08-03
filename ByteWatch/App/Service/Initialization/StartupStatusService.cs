namespace ByteWatch.App.Services.Initialization;

public class StartupStatusService
{
    public event Action<string>? StatusChanged;

    public string CurrentStatus { get; private set; } = "ByteWatch is starting...";

    public void SetStatus(string status)
    {
        CurrentStatus = status;
        StatusChanged?.Invoke(status);
    }
}