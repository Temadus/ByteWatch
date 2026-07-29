namespace ByteWatch.Api.Identity.Permissions;

public static class UserPermissions
{
    public const string View = "User.View";
    public const string ViewAll = "User.ViewAll";
    public const string Delete = "User.Delete";

    public static readonly string[] All =
    {
        View,
        ViewAll,
        Delete
    };
}