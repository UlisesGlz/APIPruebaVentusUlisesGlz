namespace PruebaVentusUlisesGlz.Domain.Entities;

public class TaskAudit
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Title { get; set; }
    public int? PriorityId { get; set; }
    public int? StatusId { get; set; }
    public string? AssignedUser { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime ModifiedDate { get; set; }
}
