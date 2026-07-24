using PruebaVentusUlisesGlz.Application.DTOs;
using PruebaVentusUlisesGlz.Domain.Entities;

namespace PruebaVentusUlisesGlz.Application.Mapping;

public static class TaskAuditMapper
{
    public static TaskAuditDto MapToDto(TaskAudit audit)
    {
        return new TaskAuditDto
        {
            Id = audit.Id,
            TaskId = audit.TaskId,
            Action = audit.Action,
            Title = audit.Title,
            PriorityId = audit.PriorityId.HasValue ? TaskCatalogMapper.ToPriorityEnum(audit.PriorityId.Value) : null,
            StatusId = audit.StatusId.HasValue ? TaskCatalogMapper.ToStatusEnum(audit.StatusId.Value) : null,
            AssignedUser = audit.AssignedUser,
            ModifiedBy = audit.ModifiedBy,
            ModifiedDate = audit.ModifiedDate
        };
    }
}
