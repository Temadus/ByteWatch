namespace ByteWatch.Api.Identity.Permissions.Roles;

public static class AdminRole
{
    public static readonly string Name = "Admin";

    public static readonly string[] Permissions =
    {        
        MediaPermissions.Create,
        MediaPermissions.Update,
        MediaPermissions.Delete,

        UserPermissions.ViewAll
    };
}