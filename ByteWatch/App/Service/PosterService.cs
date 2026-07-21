using Microsoft.Maui.Controls;

namespace ByteWatch.App.Services;

public static class PosterService
{
    public static ImageSource? GetPoster(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return ImageSource.FromFile("poster_placeholder.png");

        try
        {
            return ImageSource.FromUri(new Uri(url));
        }
        catch
        {
            return ImageSource.FromFile("poster_placeholder.png");
        }
    }
}