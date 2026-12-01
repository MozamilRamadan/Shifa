
using Microsoft.EntityFrameworkCore;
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


    public async Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? action,
        string? entityName,
        int? userId)
    {
        var query = _context.AuditLogs
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(action))
        {
            query = query.Where(a => a.Action == action);
        }

        if (!string.IsNullOrWhiteSpace(entityName))
        {
            query = query.Where(a => a.EntityName == entityName);
        }

        if (userId.HasValue)
        {
            query = query.Where(a => a.UserId == userId.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(a => a.Timestamp)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }


}
