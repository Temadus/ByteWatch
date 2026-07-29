namespace ByteWatch.Api.Identity.Permissions.Roles;

public static class AdminRole
{
    public static readonly string Name = "Admin";

    public static readonly string[] Permissions =
    {
        UserMediaPermissions.Create,
        UserMediaPermissions.UpdateOwn,
        UserMediaPermissions.DeleteOwn,

        MediaPermissions.Create,
        MediaPermissions.Update,
        MediaPermissions.Delete,

        UserPermissions.ViewAll,
        UserPermissions.View,

        RoleManagementPermissions.UpdateUser,
        RoleManagementPermissions.UpdateModerator
    };
}