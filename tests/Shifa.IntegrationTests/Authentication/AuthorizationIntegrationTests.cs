
using Microsoft.Extensions.DependencyInjection;
using Shifa.Infrastructure.Persistence;
using Shifa.IntegrationTests.Infrastructure;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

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


    [Fact]
    public async Task PatientRecords_AsAnotherPatient_ShouldReturnForbidden()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        const string password = "StrongPass123!";

        async Task<int> RegisterPatient(string email)
        {
            var response = await client.PostAsJsonAsync(
                "/api/Authentication/register",
                new
                {
                    firstName = "Integration",
                    lastName = "Patient",
                    email,
                    password,
                    confirmPassword = password
                });

            var body = await response.Content.ReadAsStringAsync();

            Assert.True(
                response.StatusCode == HttpStatusCode.OK,
                $"Registration failed: {body}");

            using var json = JsonDocument.Parse(body);

            return json.RootElement
                .GetProperty("userId")
                .GetInt32();
        }

        var firstEmail = $"owner.{Guid.NewGuid():N}@example.test";
        var secondEmail = $"other.{Guid.NewGuid():N}@example.test";

        await RegisterPatient(firstEmail);
        var secondUserId = await RegisterPatient(secondEmail);

        int secondPatientId;

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<ShifaDbContext>();

            secondPatientId = await dbContext.Patients
                .Where(p => p.UserId == secondUserId)
                .Select(p => p.Id)
                .SingleAsync();
        }

        var loginResponse = await client.PostAsJsonAsync(
            "/api/Authentication/login",
            new
            {
                email = firstEmail,
                password
            });

        var loginBody = await loginResponse.Content.ReadAsStringAsync();

        Assert.True(
            loginResponse.StatusCode == HttpStatusCode.OK,
            $"Login failed: {loginBody}");

        using var loginJson = JsonDocument.Parse(loginBody);

        var accessToken = loginJson.RootElement
            .GetProperty("accessToken")
            .GetString();

        Assert.False(string.IsNullOrWhiteSpace(accessToken));

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer", accessToken);

        var response = await client.GetAsync(
            $"/api/MedicalRecords/patient/{secondPatientId}");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }


    [Fact]
    public async Task PatientRecords_AsOwner_ShouldReturnSuccess()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        const string password = "StrongPass123!";
        var email = $"owner.{Guid.NewGuid():N}@example.test";

        var registerResponse = await client.PostAsJsonAsync(
            "/api/Authentication/register",
            new
            {
                firstName = "Integration",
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

        int userId;

        using (var json = JsonDocument.Parse(registerBody))
        {
            userId = json.RootElement
                .GetProperty("userId")
                .GetInt32();
        }

        int patientId;

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<ShifaDbContext>();

            patientId = await dbContext.Patients
                .Where(p => p.UserId == userId)
                .Select(p => p.Id)
                .SingleAsync();
        }

        var loginResponse = await client.PostAsJsonAsync(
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

        var accessToken = loginJson.RootElement
            .GetProperty("accessToken")
            .GetString();

        Assert.False(string.IsNullOrWhiteSpace(accessToken));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await client.GetAsync(
            $"/api/MedicalRecords/patient/{patientId}");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }


}
