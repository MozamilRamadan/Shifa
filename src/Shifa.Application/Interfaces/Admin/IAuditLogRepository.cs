
using Shifa.Domain.Entities.Administration;

namespace Shifa.Application.Interfaces.Admin;

public interface IAuditLogRepository
{
    Task AddAsync(AuditLog auditLog);
}
