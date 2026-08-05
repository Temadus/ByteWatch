namespace ByteWatch.App.Configuration;

public class ApiSettings
{
    public string BaseUrl { get; init; } =
        DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5214"
            : "http://localhost:5214";

    public string Auth => $"{BaseUrl}/api/auth";
    public string Media => $"{BaseUrl}/api/media";
    public string UserMedia => $"{BaseUrl}/api/usermedia";
    public string Friends => $"{BaseUrl}/api/friends";
    public string Users => $"{BaseUrl}/api/users";
}