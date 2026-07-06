namespace ByteWatch.App.Services.Initialization;

public class MediaInitializationTask : IInitializationTask
{
    private readonly MediaService _mediaService;

    public MediaInitializationTask(MediaService mediaService)
    {
        _mediaService = mediaService;
    }

    public async Task InitializeAsync()
    {
        await _mediaService.InitializeAsync();
    }
}