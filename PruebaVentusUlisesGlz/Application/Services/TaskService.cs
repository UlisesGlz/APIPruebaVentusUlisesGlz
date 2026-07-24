using Microsoft.EntityFrameworkCore;
using PruebaVentusUlisesGlz.Application.DTOs;
using PruebaVentusUlisesGlz.Application.Helpers;
using PruebaVentusUlisesGlz.Application.Interfaces;
using PruebaVentusUlisesGlz.Application.Mapping;
using PruebaVentusUlisesGlz.Application.Validation;
using PruebaVentusUlisesGlz.Infrastructure.Data;
using TaskPriority = PruebaVentusUlisesGlz.Domain.Enums.TaskPriority;
using TaskStatus = PruebaVentusUlisesGlz.Domain.Enums.TaskStatus;
using DomainTask = PruebaVentusUlisesGlz.Domain.Entities.Task;

namespace PruebaVentusUlisesGlz.Application.Services;

public class TaskService : ITaskService
{
    private readonly TaskDbContext _context;
    public TaskService(TaskDbContext context)
    {
        _context = context;
    }
    public async Task<PagedTaskResult> GetTasksAsync(TaskQueryFilters filters, CancellationToken cancellationToken = default)
    {
        var normalizedPage = PaginationHelper.NormalizePageNumber(filters.Page);
        var normalizedPageSize = PaginationHelper.NormalizePageSize(filters.PageSize);
        var query = BuildFilteredQuery(filters);
        var totalCount = await query.CountAsync(cancellationToken);
        var tasks = await FetchPagedTasksAsync(query, normalizedPage, normalizedPageSize, cancellationToken);
        return BuildPagedResult(tasks, normalizedPage, normalizedPageSize, totalCount);
    }
    public async Task<TaskDto?> GetTaskByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await FindTaskWithoutTrackingAsync(id, cancellationToken);
        if (task is null)
            return null;
        return TaskMapper.MapToDto(task);
    }
    public async Task<TaskDto> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var createdAt = DateTime.UtcNow;
        TaskDateValidator.ValidateCreateDates(createdAt, request.StartDate, request.EndDate, request.DueDate, request.Status);
        var task = TaskMapper.MapToEntity(request, createdAt);
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(cancellationToken);
        return TaskMapper.MapToDto(task);
    }
    public async Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var task = await FindTrackedTaskByIdAsync(id, cancellationToken);
        if (task is null)
            return null;
        TaskDateValidator.ValidateUpdateDates(task.CreatedAt, request.StartDate, request.EndDate, request.DueDate, request.Status);
        TaskMapper.ApplyUpdate(task, request);
        await _context.SaveChangesAsync(cancellationToken);
        return TaskMapper.MapToDto(task);
    }
    public async Task<bool> DeleteTaskAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await FindTrackedTaskByIdAsync(id, cancellationToken);
        if (task is null)
            return false;
        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
    private IQueryable<DomainTask> BuildFilteredQuery(TaskQueryFilters filters)
    {
        IQueryable<DomainTask> query = _context.Tasks.AsQueryable().AsNoTracking();
        query = ApplyStatusFilter(query, filters.Status);
        query = ApplyPriorityFilter(query, filters.Priority);
        query = ApplyAssignedUserFilter(query, filters.AssignedUser);
        query = ApplyStartDateFilter(query, filters.StartDate);
        query = ApplyEndDateFilter(query, filters.EndDate);
        return query;
    }
    private static IQueryable<DomainTask> ApplyStatusFilter(IQueryable<DomainTask> query, TaskStatus? status)
    {
        if (!status.HasValue)
            return query;
        return query.Where(task => task.StatusId == TaskCatalogMapper.ToStatusId(status.Value));
    }
    private static IQueryable<DomainTask> ApplyPriorityFilter(IQueryable<DomainTask> query, TaskPriority? priority)
    {
        if (!priority.HasValue)
            return query;
        return query.Where(task => task.PriorityId == TaskCatalogMapper.ToPriorityId(priority.Value));
    }
    private static IQueryable<DomainTask> ApplyAssignedUserFilter(IQueryable<DomainTask> query, string? assignedUser)
    {
        if (string.IsNullOrWhiteSpace(assignedUser))
            return query;
        return query.Where(task => task.AssignedUser == assignedUser);
    }
    private static IQueryable<DomainTask> ApplyStartDateFilter(IQueryable<DomainTask> query, DateTime? startDate)
    {
        if (!startDate.HasValue)
            return query;
        return query.Where(task => task.StartDate >= startDate.Value);
    }
    private static IQueryable<DomainTask> ApplyEndDateFilter(IQueryable<DomainTask> query, DateTime? endDate)
    {
        if (!endDate.HasValue)
            return query;
        return query.Where(task => task.EndDate <= endDate.Value);
    }
    private static async Task<List<DomainTask>> FetchPagedTasksAsync(IQueryable<DomainTask> query, int page, int pageSize, CancellationToken cancellationToken)
    {
        var skip = (page - 1) * pageSize;
        return await query
            .OrderByDescending(task => task.CreatedAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
    private static PagedTaskResult BuildPagedResult(IReadOnlyList<DomainTask> tasks, int page, int pageSize, int totalCount)
    {
        var items = tasks.Select(TaskMapper.MapToDto).ToList();
        var totalPages = PaginationHelper.CalculateTotalPages(totalCount, pageSize);
        return new PagedTaskResult
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }
    private Task<DomainTask?> FindTrackedTaskByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _context.Tasks.FirstOrDefaultAsync(task => task.Id == id, cancellationToken);
    }
    private Task<DomainTask?> FindTaskWithoutTrackingAsync(int id, CancellationToken cancellationToken)
    {
        return _context.Tasks.AsNoTracking().FirstOrDefaultAsync(task => task.Id == id, cancellationToken);
    }
}
