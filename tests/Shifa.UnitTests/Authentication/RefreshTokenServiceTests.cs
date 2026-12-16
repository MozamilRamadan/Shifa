
using Microsoft.AspNetCore.DataProtection;
using Shifa.Infrastructure.Authentication;

namespace Shifa.UnitTests.Authentication;

public class RefreshTokenServiceTests
{
    private readonly RefreshTokenService _service =
        new(new EphemeralDataProtectionProvider());

    [Fact]
    public void GenerateRefreshToken_ShouldReturnValidRandomToken()
    {
        var token1 = _service.GenerateRefreshToken();
        var token2 = _service.GenerateRefreshToken();

        Assert.False(string.IsNullOrWhiteSpace(token1));
        Assert.NotEqual(token1, token2);

        var bytes = Convert.FromBase64String(token1);
        Assert.Equal(64, bytes.Length);
    }

    [Fact]
    public void HashToken_ShouldReturnConsistentHash()
    {
        var token = "test-refresh-token";

        var hash1 = _service.HashToken(token);
        var hash2 = _service.HashToken(token);

        Assert.Equal(hash1, hash2);
        Assert.NotEqual(token, hash1);
    }

    [Fact]
    public void ProtectToken_ShouldBeReversible()
    {
        var token = _service.GenerateRefreshToken();

        var protectedToken = _service.ProtectToken(token);

        Assert.NotEqual(token, protectedToken);
        Assert.Equal(token, _service.UnprotectToken(protectedToken));
    }

    [Fact]
    public void UnprotectToken_ShouldReturnNull_WhenTokenIsInvalid()
    {
        var result = _service.UnprotectToken("invalid-protected-token");

        Assert.Null(result);
    }
}
