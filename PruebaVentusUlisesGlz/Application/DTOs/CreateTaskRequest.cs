using System.ComponentModel.DataAnnotations;
using TaskPriority = PruebaVentusUlisesGlz.Domain.Enums.TaskPriority;
using TaskStatus = PruebaVentusUlisesGlz.Domain.Enums.TaskStatus;

namespace PruebaVentusUlisesGlz.Application.DTOs;

public class CreateTaskRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(2000)]
    public string? Description { get; set; }
    [Required]
    public TaskPriority Priority { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? EndDate { get; set; }
    [Required]
    public TaskStatus Status { get; set; }
    [MaxLength(100)]
    public string? AssignedUser { get; set; }
}
