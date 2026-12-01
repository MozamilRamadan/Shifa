namespace Shifa.Application.Interfaces.Authentication;

public interface IRefreshTokenService
{
    string GenerateRefreshToken();

    string HashToken(string token);

    string ProtectToken(string token);

    string? UnprotectToken(string protectedToken);
}