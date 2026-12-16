
namespace Shifa.Infrastructure.Authentication;

public interface IRefreshTokenFamilyLock
{
    Task AcquireAsync(Guid familyId);
}
