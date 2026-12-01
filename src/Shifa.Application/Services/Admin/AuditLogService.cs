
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
}
