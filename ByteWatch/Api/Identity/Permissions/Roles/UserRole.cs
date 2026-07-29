namespace ByteWatch.Api.Identity.Permissions.Roles;

public static class UserRole
{
    public static readonly string Name = "User";

    public static readonly string[] Permissions =
    {
        UserMediaPermissions.Create,
        UserMediaPermissions.UpdateOwn,
        UserMediaPermissions.DeleteOwn
    };
}