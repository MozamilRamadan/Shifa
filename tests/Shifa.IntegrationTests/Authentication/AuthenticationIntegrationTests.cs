
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Shifa.IntegrationTests.Infrastructure;

namespace Shifa.IntegrationTests.Authentication;

public class AuthenticationIntegrationTests
    : IClassFixture<ShifaApiFactory>
{
    private readonly HttpClient _client;

    public AuthenticationIntegrationTests(ShifaApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_ThenLogin_ShouldReturnValidAuthenticationTokens()
    {
        // Arrange
        var email = $"integration.{Guid.NewGuid():N}@example.test";
        const string password = "StrongPass123!";

        var registerRequest = new
        {
            firstName = "Integration",
            lastName = "Patient",
            email,
            password,
            confirmPassword = password
        };

        // Act: Register
        var registerResponse = await _client.PostAsJsonAsync(
            "/api/Authentication/register",
            registerRequest);

        var registerBody =
            await registerResponse.Content.ReadAsStringAsync();

        Assert.True(
            registerResponse.StatusCode == HttpStatusCode.OK,
            $"Registration failed: {registerBody}");

        using var registerJson = JsonDocument.Parse(registerBody);
        var registerRoot = registerJson.RootElement;

        Assert.Equal(
            email,
            registerRoot.GetProperty("email").GetString());

        Assert.False(string.IsNullOrWhiteSpace(
            registerRoot.GetProperty("accessToken").GetString()));

        Assert.False(string.IsNullOrWhiteSpace(
            registerRoot.GetProperty("refreshToken").GetString()));

        Assert.Contains(
            "Patient",
            registerRoot.GetProperty("roles")
                .EnumerateArray()
                .Select(role => role.GetString()));

        // Act: Login
        var loginResponse = await _client.PostAsJsonAsync(
            "/api/Authentication/login",
            new
            {
                email,
                password
            });

        var loginBody =
            await loginResponse.Content.ReadAsStringAsync();

        Assert.True(
            loginResponse.StatusCode == HttpStatusCode.OK,
            $"Login failed: {loginBody}");

        using var loginJson = JsonDocument.Parse(loginBody);
        var loginRoot = loginJson.RootElement;

        // Assert
        Assert.Equal(
            email,
            loginRoot.GetProperty("email").GetString());

        Assert.False(string.IsNullOrWhiteSpace(
            loginRoot.GetProperty("accessToken").GetString()));

        Assert.False(string.IsNullOrWhiteSpace(
            loginRoot.GetProperty("refreshToken").GetString()));

        Assert.Equal(
            registerRoot.GetProperty("userId").GetInt32(),
            loginRoot.GetProperty("userId").GetInt32());
    }
}
