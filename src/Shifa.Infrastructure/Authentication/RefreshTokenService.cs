
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Shifa.Application.Interfaces.Authentication;

namespace Shifa.Infrastructure.Authentication;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly IDataProtector _dataProtector;

    public RefreshTokenService(IDataProtectionProvider dataProtectionProvider)
    {
        _dataProtector = dataProtectionProvider.CreateProtector(
            "Shifa.Authentication.RefreshToken");
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomBytes);
    }

    public string HashToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = SHA256.HashData(bytes);

        return Convert.ToBase64String(hash);
    }

    public string ProtectToken(string token)
    {
        return _dataProtector.Protect(token);
    }

    public string? UnprotectToken(string protectedToken)
    {
        try
        {
            return _dataProtector.Unprotect(protectedToken);
        }
        catch (CryptographicException)
        {
            return null;
        }
    }
}
