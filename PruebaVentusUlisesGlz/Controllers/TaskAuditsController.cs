using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaVentusUlisesGlz.Application.DTOs;
using PruebaVentusUlisesGlz.Application.Interfaces;

namespace PruebaVentusUlisesGlz.Controllers;

[ApiController]
[Authorize]
[Route("api/task-audits")]
public class TaskAuditsController : ControllerBase
{
    private readonly ITaskAuditService _taskAuditService;
    public TaskAuditsController(ITaskAuditService taskAuditService)
    {
        _taskAuditService = taskAuditService;
    }
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaskAuditDto>>> GetAuditHistory(CancellationToken cancellationToken = default)
    {
        var audits = await _taskAuditService.GetAuditHistoryAsync(cancellationToken);
        return Ok(audits);
    }
}
