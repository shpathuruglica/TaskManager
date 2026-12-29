using System.ComponentModel.DataAnnotations;
namespace TaskManager.Api.Entities;

public class TaskComment
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public TaskItem Task { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public AppUser User { get; set; } = null!;

    [MaxLength(2000)]
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

}
