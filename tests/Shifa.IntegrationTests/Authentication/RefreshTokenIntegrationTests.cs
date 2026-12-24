
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Shifa.IntegrationTests.Infrastructure;

namespace Shifa.IntegrationTests.Authentication;

public class RefreshTokenIntegrationTests
{
    private const string Password = "StrongPass123!";

    [Fact]
    public async Task Refresh_WithValidToken_ShouldRotateRefreshToken()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var oldRefreshToken =
            await RegisterAndGetRefreshTokenAsync(client);

        var response = await client.PostAsJsonAsync(
            "/api/Authentication/refresh",
            new { refreshToken = oldRefreshToken });

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Refresh failed: {body}");

        using var json = JsonDocument.Parse(body);
        var root = json.RootElement;

        var newRefreshToken =
            root.GetProperty("refreshToken").GetString();

        Assert.False(string.IsNullOrWhiteSpace(newRefreshToken));
        Assert.NotEqual(oldRefreshToken, newRefreshToken);

        Assert.False(string.IsNullOrWhiteSpace(
            root.GetProperty("accessToken").GetString()));
    }

    [Fact]
    public async Task Refresh_ReusingOldTokenDuringGracePeriod_ShouldReturnSameReplacementToken()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var oldRefreshToken =
            await RegisterAndGetRefreshTokenAsync(client);

        var firstResponse = await client.PostAsJsonAsync(
            "/api/Authentication/refresh",
            new { refreshToken = oldRefreshToken });

        var firstBody = await firstResponse.Content.ReadAsStringAsync();

        Assert.True(
            firstResponse.StatusCode == HttpStatusCode.OK,
            $"First refresh failed: {firstBody}");

        using var firstJson = JsonDocument.Parse(firstBody);

        var replacementToken = firstJson.RootElement
            .GetProperty("refreshToken")
            .GetString();

        var secondResponse = await client.PostAsJsonAsync(
            "/api/Authentication/refresh",
            new { refreshToken = oldRefreshToken });

        var secondBody = await secondResponse.Content.ReadAsStringAsync();

        Assert.True(
            secondResponse.StatusCode == HttpStatusCode.OK,
            $"Grace-period refresh failed: {secondBody}");

        using var secondJson = JsonDocument.Parse(secondBody);

        Assert.Equal(
            replacementToken,
            secondJson.RootElement
                .GetProperty("refreshToken")
                .GetString());
    }

    [Fact]
    public async Task Refresh_WithInvalidToken_ShouldReturnUnauthorized()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/Authentication/refresh",
            new { refreshToken = "invalid-refresh-token" });

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task Logout_ShouldInvalidateRefreshToken()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var refreshToken =
            await RegisterAndGetRefreshTokenAsync(client);

        var logoutResponse = await client.PostAsJsonAsync(
            "/api/Authentication/logout",
            new { refreshToken });

        var logoutBody =
            await logoutResponse.Content.ReadAsStringAsync();

        Assert.True(
            logoutResponse.StatusCode == HttpStatusCode.OK,
            $"Logout failed: {logoutBody}");

        var refreshResponse = await client.PostAsJsonAsync(
            "/api/Authentication/refresh",
            new { refreshToken });

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            refreshResponse.StatusCode);
    }

    private static async Task<string> RegisterAndGetRefreshTokenAsync(
        HttpClient client)
    {
        var email = $"refresh.{Guid.NewGuid():N}@example.test";

        var response = await client.PostAsJsonAsync(
            "/api/Authentication/register",
            new
            {
                firstName = "Refresh",
                lastName = "Patient",
                email,
                password = Password,
                confirmPassword = Password
            });

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Registration failed: {body}");

        using var json = JsonDocument.Parse(body);

        var refreshToken = json.RootElement
            .GetProperty("refreshToken")
            .GetString();

        Assert.False(string.IsNullOrWhiteSpace(refreshToken));

        return refreshToken!;
    }
}
