using System.ComponentModel.DataAnnotations;
namespace TaskManager.Api.Entities;

public class ActivityLog
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public AppUser User { get; set; } = null!;

    [MaxLength(50)]
    public string Action { get; set; } = string.Empty;
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}