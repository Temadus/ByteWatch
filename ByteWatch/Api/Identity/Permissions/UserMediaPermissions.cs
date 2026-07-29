namespace ByteWatch.Api.Identity.Permissions;

public static class UserMediaPermissions
{
    public const string Create = "UserMedia.Create";
    public const string UpdateOwn = "UserMedia.UpdateOwn";
    public const string DeleteOwn = "UserMedia.DeleteOwn";

    public static readonly string[] All =
    {
        Create,
        UpdateOwn,
        DeleteOwn
    };
}