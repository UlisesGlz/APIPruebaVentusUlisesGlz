using PruebaVentusUlisesGlz.Application.DTOs;
using TaskPriority = PruebaVentusUlisesGlz.Domain.Enums.TaskPriority;
using TaskStatus = PruebaVentusUlisesGlz.Domain.Enums.TaskStatus;
using DomainTask = PruebaVentusUlisesGlz.Domain.Entities.Task;

namespace PruebaVentusUlisesGlz.Application.Mapping;

public static class TaskMapper
{
    public static TaskDto MapToDto(DomainTask task)
    {
        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            PriorityId = TaskCatalogMapper.ToPriorityEnum(task.PriorityId),
            CreatedAt = task.CreatedAt,
            StartDate = task.StartDate,
            DueDate = task.DueDate,
            EndDate = task.EndDate,
            StatusId = TaskCatalogMapper.ToStatusEnum(task.StatusId),
            AssignedUser = task.AssignedUser
        };
    }
    public static DomainTask MapToEntity(CreateTaskRequest request, DateTime createdAt)
    {
        return new DomainTask
        {
            Title = request.Title,
            Description = request.Description,
            PriorityId = TaskCatalogMapper.ToPriorityId(request.Priority),
            CreatedAt = createdAt,
            StartDate = request.StartDate,
            DueDate = request.DueDate,
            EndDate = request.EndDate,
            StatusId = TaskCatalogMapper.ToStatusId(request.Status),
            AssignedUser = request.AssignedUser
        };
    }
    public static void ApplyUpdate(DomainTask task, UpdateTaskRequest request)
    {
        task.Title = request.Title;
        task.Description = request.Description;
        task.PriorityId = TaskCatalogMapper.ToPriorityId(request.Priority);
        task.StartDate = request.StartDate;
        task.DueDate = request.DueDate;
        task.EndDate = request.EndDate;
        task.StatusId = TaskCatalogMapper.ToStatusId(request.Status);
        task.AssignedUser = request.AssignedUser;
    }
}
