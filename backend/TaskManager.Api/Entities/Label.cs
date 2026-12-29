using System.ComponentModel.DataAnnotations;


namespace TaskManager.Api.Entities;

public class Label
{
    public int Id { get; set; }
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(7)]
    public string Color { get; set; } = string.Empty;
}