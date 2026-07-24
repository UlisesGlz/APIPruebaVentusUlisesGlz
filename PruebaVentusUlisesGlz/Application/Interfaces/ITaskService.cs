using PruebaVentusUlisesGlz.Application.DTOs;

namespace PruebaVentusUlisesGlz.Application.Interfaces;

public interface ITaskService
{
    Task<PagedTaskResult> GetTasksAsync(TaskQueryFilters filters, CancellationToken cancellationToken = default);
    Task<TaskDto?> GetTaskByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TaskDto> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken = default);
    Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteTaskAsync(int id, CancellationToken cancellationToken = default);
}
