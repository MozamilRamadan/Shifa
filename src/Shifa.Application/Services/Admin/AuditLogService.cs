
using Shifa.Application.Interfaces.Admin;
using Shifa.Domain.Entities.Administration;

namespace Shifa.Application.Services.Admin;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _auditLogRepository;

    public AuditLogService(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    public Task LogAsync(AuditLog auditLog)
    {
        ArgumentNullException.ThrowIfNull(auditLog);

        return _auditLogRepository.AddAsync(auditLog);
    }
    public Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? action,
        string? entityName,
        int? userId)
    {
        if (pageNumber < 1)
            throw new ArgumentException("Page number must be greater than zero.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException("Page size must be between 1 and 100.");

        return _auditLogRepository.GetPagedAsync(
            pageNumber,
            pageSize,
            action,
            entityName,
            userId);
    }
}
