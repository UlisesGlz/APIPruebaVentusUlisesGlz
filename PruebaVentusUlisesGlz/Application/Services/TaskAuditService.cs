using Microsoft.EntityFrameworkCore;
using PruebaVentusUlisesGlz.Application.DTOs;
using PruebaVentusUlisesGlz.Application.Interfaces;
using PruebaVentusUlisesGlz.Application.Mapping;
using PruebaVentusUlisesGlz.Infrastructure.Data;

namespace PruebaVentusUlisesGlz.Application.Services;

public class TaskAuditService : ITaskAuditService
{
    private readonly TaskDbContext _context;
    public TaskAuditService(TaskDbContext context)
    {
        _context = context;
    }
    public async Task<IReadOnlyList<TaskAuditDto>> GetAuditHistoryAsync(CancellationToken cancellationToken = default)
    {
        var audits = await FetchOrderedAuditsAsync(cancellationToken);
        return MapAuditsToDto(audits);
    }
    private Task<List<Domain.Entities.TaskAudit>> FetchOrderedAuditsAsync(CancellationToken cancellationToken)
    {
        return _context.TaskAudits
            .AsNoTracking()
            .OrderByDescending(audit => audit.ModifiedDate)
            .ToListAsync(cancellationToken);
    }
    private static IReadOnlyList<TaskAuditDto> MapAuditsToDto(IReadOnlyList<Domain.Entities.TaskAudit> audits)
    {
        return audits.Select(TaskAuditMapper.MapToDto).ToList();
    }
}
