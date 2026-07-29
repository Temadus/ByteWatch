using System.ComponentModel;
using System.Runtime.CompilerServices;
using ByteWatch.App.Data;
using ByteWatch.Shared.DTOs.Media;
using ByteWatch.Shared.Enums;

namespace ByteWatch.App.ViewModels;

public class MediaDetailViewModel : INotifyPropertyChanged
{
    private readonly IMediaDataSource _dataSource;

    public MediaDetailViewModel(IMediaDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    private MediaDto? _media;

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
}