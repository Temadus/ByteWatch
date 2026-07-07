using Microsoft.Maui.Controls;

namespace ByteWatch.App.Services;

public class PosterService
{
    public ImageSource? GetPoster(string? url)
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