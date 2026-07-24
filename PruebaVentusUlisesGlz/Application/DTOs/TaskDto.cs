using TaskPriority = PruebaVentusUlisesGlz.Domain.Enums.TaskPriority;
using TaskStatus = PruebaVentusUlisesGlz.Domain.Enums.TaskStatus;

namespace PruebaVentusUlisesGlz.Application.DTOs;

public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPriority PriorityId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? EndDate { get; set; }
    public TaskStatus StatusId { get; set; }
    public string? AssignedUser { get; set; }
}
