using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace TaskManager.Api.Entities;

public class AppUser : IdentityUser
{
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

}