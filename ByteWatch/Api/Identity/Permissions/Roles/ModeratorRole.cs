namespace ByteWatch.Api.Identity.Permissions.Roles;

public static class ModeratorRole
{
    public static readonly string Name = "Moderator";

    public static readonly string[] Permissions =
    { 
        UserMediaPermissions.Create,
        UserMediaPermissions.UpdateOwn,
        UserMediaPermissions.DeleteOwn,

        MediaPermissions.Create,
        MediaPermissions.Update,
        MediaPermissions.Delete
    };
}