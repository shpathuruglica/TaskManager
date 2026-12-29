using System.ComponentModel.DataAnnotations;
namespace TaskManager.Api.Entities;

public class TaskAttachment
{
    public int Id { get; set; }

    public int TaskId { get; set; }
    public TaskItem Task { get; set; } = null!;
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;
    [MaxLength(500)]
    public string FilePath { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; }

}