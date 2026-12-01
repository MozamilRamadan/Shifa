
using Shifa.Domain.Entities.Administration;

namespace Shifa.Application.Interfaces.Admin;

public interface IAuditLogRepository
{
    Task AddAsync(AuditLog auditLog);

    Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? action,
        string? entityName,
        int? userId);
}
