using ByteWatch.Api.Entities;
using Microsoft.AspNetCore.Identity;

namespace ByteWatch.Api.Identity;

public class ApplicationUser : IdentityUser
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<UserMediaEntity> UserMedias { get; set; } = new();
}