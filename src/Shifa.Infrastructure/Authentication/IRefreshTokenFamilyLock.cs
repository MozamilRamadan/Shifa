
namespace Shifa.Infrastructure.Authentication;

public interface IRefreshTokenFamilyLock
{
    public IRefreshTokenFamilyLock()
    {
        _refreshTokenFamilyLock = refreshTokenFamilyLock;

    }
    Task AcquireAsync(Guid familyId);
}
