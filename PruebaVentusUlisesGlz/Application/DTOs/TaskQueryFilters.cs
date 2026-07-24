using TaskPriority = PruebaVentusUlisesGlz.Domain.Enums.TaskPriority;
using TaskStatus = PruebaVentusUlisesGlz.Domain.Enums.TaskStatus;

namespace PruebaVentusUlisesGlz.Application.DTOs;

public class TaskQueryFilters
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public TaskStatus? Status { get; set; }
    public TaskPriority? Priority { get; set; }
    public string? AssignedUser { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
