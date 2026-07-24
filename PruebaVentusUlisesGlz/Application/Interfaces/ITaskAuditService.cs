using PruebaVentusUlisesGlz.Application.DTOs;

namespace PruebaVentusUlisesGlz.Application.Interfaces;

public interface ITaskAuditService
{
    Task<IReadOnlyList<TaskAuditDto>> GetAuditHistoryAsync(CancellationToken cancellationToken = default);
}
