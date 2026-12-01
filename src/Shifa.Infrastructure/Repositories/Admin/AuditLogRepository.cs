
using Shifa.Application.Interfaces.Admin;
using Shifa.Domain.Entities.Administration;
using Shifa.Infrastructure.Persistence;

namespace Shifa.Infrastructure.Repositories.Admin;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly ShifaDbContext _context;

    public AuditLogRepository(ShifaDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AuditLog auditLog)
    {
        ArgumentNullException.ThrowIfNull(auditLog);

        await _context.AuditLogs.AddAsync(auditLog);
        await _context.SaveChangesAsync();
    }
}
