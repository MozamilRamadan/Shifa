
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Shifa.IntegrationTests.Infrastructure;

namespace Shifa.IntegrationTests.Authorization;

public class AuthorizationIntegrationTests
{
    [Fact]
    public async Task AdminDashboard_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/Admin/dashboard");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task AdminDashboard_AsPatient_ShouldReturnForbidden()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var email = $"authorization.{Guid.NewGuid():N}@example.test";
        const string password = "StrongPass123!";

        var registerResponse = await client.PostAsJsonAsync(
            "/api/Authentication/register",
            new
            {
                firstName = "Authorization",
                lastName = "Patient",
                email,
                password,
                confirmPassword = password
            });

        var registerBody =
            await registerResponse.Content.ReadAsStringAsync();

        Assert.True(
            registerResponse.StatusCode == HttpStatusCode.OK,
            $"Registration failed: {registerBody}");

        using var json = JsonDocument.Parse(registerBody);

        var accessToken = json.RootElement
            .GetProperty("accessToken")
            .GetString();

        Assert.False(string.IsNullOrWhiteSpace(accessToken));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await client.GetAsync("/api/Admin/dashboard");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Fact]
    public async Task AdminDashboard_AsAdmin_ShouldReturnSuccess()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var loginResponse = await client.PostAsJsonAsync(
            "/api/Authentication/login",
            new
            {
                email = "integration.admin@shifa.local",
                password = "TestAdmin123"
            });

        var loginBody =
            await loginResponse.Content.ReadAsStringAsync();

        Assert.True(
            loginResponse.StatusCode == HttpStatusCode.OK,
            $"Admin login failed: {loginBody}");

        using var json = JsonDocument.Parse(loginBody);

        var accessToken = json.RootElement
            .GetProperty("accessToken")
            .GetString();

        Assert.False(string.IsNullOrWhiteSpace(accessToken));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await client.GetAsync("/api/Admin/dashboard");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }
}
