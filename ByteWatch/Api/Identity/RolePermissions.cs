namespace ByteWatch.Api.Identity;

public static class RolePermisions
{
    public static readonly Dictionary<string, string[]> Permissions = new()
    {
        {
            Roles.User,
            new[]
            {
                Permissions.UserMediaCreate,
                Permissions.UserMediaUpdateOwn,
                Permissions.UserMediaDeleteOwn,
            }
        },
        {
            Roles.Moderator,
            new[]
            {
                Permissions.UserMediaCreate,
                Permissions.UserMediaUpdateOwn,
                Permissions.UserMediaDeleteOwn,

                Permissions.UserView
            }
        },
        {
            Roles.Admin,
            new[]
            {
                Permissions.UserViewAll,

                Permissions.RoleView,
                Permissions.RoleManage,

                Permissions.MediaCreate,
                Permissions.MediaUpdate,
                Permissions.MediaDelete
            }
        },
        {
            Roles.Developer,
            new[]
            {
                Permissions.DeveloperAll
            }
        }
    };
}