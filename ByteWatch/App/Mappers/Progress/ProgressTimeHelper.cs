namespace ByteWatch.App.Mappers.Progress;

public static class ProgressTimeHelper
{
    public static string FormatSeconds(double seconds)
    {
        var time = TimeSpan.FromSeconds(seconds);

        if (time.TotalHours >= 1)
        {
            return $"{(int)time.TotalHours}h {time.Minutes}m {time.Seconds}s";
        }

        if (time.TotalMinutes >= 1)
        {
            return $"{time.Minutes}m {time.Seconds}s";
        }


        return $"{time.Seconds}s";
    }
}