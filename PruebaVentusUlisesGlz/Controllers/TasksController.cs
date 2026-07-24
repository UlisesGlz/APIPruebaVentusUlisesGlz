using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaVentusUlisesGlz.Application.DTOs;
using PruebaVentusUlisesGlz.Application.Exceptions;
using PruebaVentusUlisesGlz.Application.Interfaces;

namespace PruebaVentusUlisesGlz.Controllers;

[ApiController]
[Authorize]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }
    [HttpGet]
    public async Task<ActionResult<PagedTaskResult>> GetTasks([FromQuery] TaskQueryFilters filters, CancellationToken cancellationToken = default)
    {
        var result = await _taskService.GetTasksAsync(filters, cancellationToken);
        return Ok(result);
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskDto>> GetTaskById(int id, CancellationToken cancellationToken = default)
    {
        var task = await _taskService.GetTaskByIdAsync(id, cancellationToken);
        if (task is null)
            return NotFound();
        return Ok(task);
    }
    [HttpPost]
    public async Task<ActionResult<TaskDto>> CreateTask([FromBody] CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var createdTask = await _taskService.CreateTaskAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetTaskById), new { id = createdTask.Id }, createdTask);
        }
        catch (TaskValidationException exception)
        {
            return StatusCode(exception.StatusCode, exception.Message);
        }
    }
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaskDto>> UpdateTask(int id, [FromBody] UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var updatedTask = await _taskService.UpdateTaskAsync(id, request, cancellationToken);
            if (updatedTask is null)
                return NotFound();
            return Ok(updatedTask);
        }
        catch (TaskValidationException exception)
        {
            return StatusCode(exception.StatusCode, exception.Message);
        }
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTask(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _taskService.DeleteTaskAsync(id, cancellationToken);
        if (!deleted)
            return NotFound();
        return NoContent();
    }
}
