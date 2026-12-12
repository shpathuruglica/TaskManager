using Microsoft.AspNetCore.Identity;

namespace TaskManager.Api.Entities;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

}