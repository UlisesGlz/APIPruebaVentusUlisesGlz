using System.ComponentModel.DataAnnotations;

namespace PruebaVentusUlisesGlz.Domain.Entities;

public class Task
{
    public int Id { get; set; }
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(2000)]
    public string? Description { get; set; }
    public int PriorityId { get; set; }
    public TaskPriorityCatalog Priority { get; set; } = null!;
    [Required]
    public DateTime CreatedAt { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int StatusId { get; set; }
    public TaskStatusCatalog Status { get; set; } = null!;
    [MaxLength(100)]
    public string? AssignedUser { get; set; }
}
