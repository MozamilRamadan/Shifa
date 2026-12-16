
using Microsoft.EntityFrameworkCore;
using Shifa.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Shifa.Infrastructure.Authentication;

public class PostgreSqlRefreshTokenFamilyLock
    : IRefreshTokenFamilyLock
{
    private readonly ShifaDbContext _context;

    public PostgreSqlRefreshTokenFamilyLock(ShifaDbContext context)
    {
        _context = context;
    }

    public async Task AcquireAsync(Guid familyId)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT pg_advisory_xact_lock(hashtextextended({familyId.ToString()}, 0))");
    }
}
