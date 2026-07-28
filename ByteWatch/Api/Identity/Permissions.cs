namespace ByteWatch.Api.Identity;

public static class Permissions
{
    #region User
    public const string UserMediaCreate = "UserMedia.Create";
    public const string UserMediaUpdateOwn = "UserMedia.UpdateOwn";
    public const string UserMediaDeleteOwn = "UserMedia.DeleteOwn";
    #endregion

    #region Moderator
    public const string UserView = "User.View";
    #endregion

    #region Admin
    public const string UserViewAll = "User.ViewAll";

    public const string RoleView = "Role.View";
    public const string RoleManage = "Role.Manage";

    public const string MediaCreate = "Media.Create";
    public const string MediaUpdate = "Media.Update";
    public const string MediaDelete = "Media.Delete";
    #endregion

    #region Developer
    public const string DeveloperAll = "*";
    #endregion
}