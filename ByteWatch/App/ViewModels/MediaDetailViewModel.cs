using System.ComponentModel;
using System.Runtime.CompilerServices;
using ByteWatch.App.Data;
using ByteWatch.App.Mappers.Progress;
using ByteWatch.App.Services;
using ByteWatch.App.ViewModels.Progress;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.DTOs.UserMedia;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.ViewModels;

public class MediaDetailViewModel : INotifyPropertyChanged
{
    #region Dependency injection
    private readonly IMediaDataSource _dataSource;
    private readonly UserMediaService _userMediaService;

    public MediaDetailViewModel(IMediaDataSource dataSource, UserMediaService userMediaService)
    {
        _dataSource = dataSource;
        _userMediaService = userMediaService;
    }
    #endregion

    #region Properties
    private MediaDto? _media;
    private UserMediaDto? _userMedia;
    public ProgressViewModel _progress = new();
    public ProgressViewModel Progress
    {
        get => _progress;
        private set
        {
            _progress = value;
            OnPropertyChanged();
        }
    }
    public bool HasUserMedia => _userMedia != null;
    #endregion

    #region Title Section
    public string Title =>
        _media?.Title ?? "";

    public string? PosterUrl =>
        _media?.PosterUrl ?? "";

    public string Description =>
        _media?.Description ?? "";

    public MediaType Type =>
        _media?.Type ?? MediaType.Movie;

    public async Task LoadAsync(string id)
    {
        _media = await _dataSource.GetMediaDataByIdAsync(id);

        if (_media == null)
        {
            throw new Exception($"Media with id {id} not found");
        }

        await LoadProgressAsync();

        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(PosterUrl));
        OnPropertyChanged(nameof(Description));
        OnPropertyChanged(nameof(Type));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName)
        );
    }
    #endregion

    #region Progress Section
    private async Task LoadProgressAsync()
    {
        if (_media == null)
            return;
        
        _userMedia = _userMediaService.GetByMediaId(_media.Id);

        Progress = ProgressMapper.Map(_media, _userMedia);

        OnPropertyChanged(nameof(Progress));
        OnPropertyChanged(nameof(HasUserMedia));

        Progress = ProgressMapper.Map(_media, _userMedia);

        OnPropertyChanged(nameof(Progress));
        OnPropertyChanged(nameof(HasUserMedia));
    }
    #endregion
}