namespace ByteWatch.Api.Identity.Permissions;

public static class MediaPermissions
{
    public const string Create = "Media.Create";
    public const string Update = "Media.Update";
    public const string Delete = "Media.Delete";

    public static readonly string[] All =
    {
        Create,
        Update,
        Delete
    };
}