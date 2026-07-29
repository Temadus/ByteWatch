namespace ByteWatch.Api.Identity.Permissions;

public static class RoleManagementPermissions
{
    public const string Add = "Role.Add";
    public const string Remove = "Role.Remove";

    public const string UpdateUser = "Role.Update.User";
    public const string UpdateModerator = "Role.Update.Moderator";
    public const string UpdateAdmin = "Role.Update.Admin";
    public const string UpdateDeveloper = "Role.Update.Developer";

    public static readonly string[] All =
    {
        Add,
        Remove,
        UpdateUser,
        UpdateModerator,
        UpdateAdmin,
        UpdateDeveloper
    };
}