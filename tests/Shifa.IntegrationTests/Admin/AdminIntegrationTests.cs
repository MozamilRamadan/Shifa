
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Shifa.IntegrationTests.Infrastructure;

namespace Shifa.IntegrationTests.Admin;

public class AdminIntegrationTests : IClassFixture<ShifaApiFactory>
{
    private readonly ShifaApiFactory _factory;

    private const string Password = "StrongPass123!";
    private const string AdminEmail = "integration.admin@shifa.local";
    private const string AdminPassword = "TestAdmin123";

    public AdminIntegrationTests(ShifaApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetDashboard_AsAdmin_ShouldReturnDashboard()
    {
        using var client = await LoginAsAdminAsync();

        var response = await client.GetAsync("/api/Admin/dashboard");
        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Dashboard request failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.True(json.RootElement.GetProperty("totalUsers").GetInt32() >= 1);
        Assert.True(json.RootElement.GetProperty("totalPatients").GetInt32() >= 0);
        Assert.True(json.RootElement.GetProperty("totalDoctors").GetInt32() >= 0);
        Assert.True(json.RootElement.GetProperty("totalAppointments").GetInt32() >= 0);
        Assert.True(json.RootElement.GetProperty("totalMedicalRecords").GetInt32() >= 0);
    }

    [Theory]
    [InlineData("/api/Admin/users")]
    [InlineData("/api/Admin/patients")]
    [InlineData("/api/Admin/permissions")]
    [InlineData("/api/Admin/audit-logs")]
    [InlineData("/api/Admin/doctors")]
    [InlineData("/api/Admin/medical-records")]
    [InlineData("/api/Admin/appointments")]
    public async Task GetPagedResources_AsAdmin_ShouldReturnPagedResponse(string endpoint)
    {
        using var client = await LoginAsAdminAsync();

        var response = await client.GetAsync(
            $"{endpoint}?pageNumber=1&pageSize=10");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Request to {endpoint} failed: {body}");

        using var json = JsonDocument.Parse(body);

        var root = json.RootElement;

        Assert.True(root.TryGetProperty("items", out var items));
        Assert.Equal(JsonValueKind.Array, items.ValueKind);

        Assert.Equal(1, root.GetProperty("pageNumber").GetInt32());
        Assert.Equal(10, root.GetProperty("pageSize").GetInt32());

        Assert.True(root.GetProperty("totalCount").GetInt32() >= 0);
        Assert.True(root.GetProperty("totalPages").GetInt32() >= 0);
    }

    [Fact]
    public async Task GetDashboard_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Admin/dashboard");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task GetDashboard_AsPatient_ShouldReturnForbidden()
    {
        var patient = await CreatePatientAsync();

        using var client = await LoginAsync(patient.Email);

        var response = await client.GetAsync("/api/Admin/dashboard");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 101)]
    public async Task GetUsers_WithInvalidPagination_ShouldReturnBadRequest(
        int pageNumber,
        int pageSize)
    {
        using var client = await LoginAsAdminAsync();

        var response = await client.GetAsync(
            $"/api/Admin/users?pageNumber={pageNumber}&pageSize={pageSize}");

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task UpdateUserStatus_AsAdmin_ShouldDeactivateAndReactivateUser()
    {
        var patient = await CreatePatientAsync();

        using var adminClient = await LoginAsAdminAsync();

        var userId = await FindUserIdAsync(
            adminClient,
            patient.Email);

        var deactivateResponse = await adminClient.PutAsJsonAsync(
            $"/api/Admin/users/{userId}/status",
            new { isActive = false });

        var deactivateBody =
            await deactivateResponse.Content.ReadAsStringAsync();

        Assert.True(
            deactivateResponse.StatusCode == HttpStatusCode.NoContent,
            $"Deactivating user failed: {deactivateBody}");

        var reactivateResponse = await adminClient.PutAsJsonAsync(
            $"/api/Admin/users/{userId}/status",
            new { isActive = true });

        var reactivateBody =
            await reactivateResponse.Content.ReadAsStringAsync();

        Assert.True(
            reactivateResponse.StatusCode == HttpStatusCode.NoContent,
            $"Reactivating user failed: {reactivateBody}");
    }

    [Fact]
    public async Task UpdateUserStatus_WhenUserDoesNotExist_ShouldReturnNotFound()
    {
        using var client = await LoginAsAdminAsync();

        var response = await client.PutAsJsonAsync(
            $"/api/Admin/users/{int.MaxValue}/status",
            new { isActive = false });

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [Fact]
    public async Task UpdateUserStatus_AsPatient_ShouldReturnForbidden()
    {
        var patient = await CreatePatientAsync();

        using var client = await LoginAsync(patient.Email);

        var response = await client.PutAsJsonAsync(
            "/api/Admin/users/1/status",
            new { isActive = false });

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Fact]
    public async Task UpdateDoctorApplicationStatus_AsAdmin_ShouldApproveDoctor()
    {
        var doctor = await CreatePendingDoctorAsync();

        using var adminClient = await LoginAsAdminAsync();

        var response = await adminClient.PutAsJsonAsync(
            $"/api/Admin/doctors/{doctor.DoctorId}/application-status",
            new { applicationStatus = 2 });

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.NoContent,
            $"Approving doctor failed: {body}");
    }

    [Fact]
    public async Task UpdateDoctorApplicationStatus_AsAdmin_ShouldRejectDoctor()
    {
        var doctor = await CreatePendingDoctorAsync();

        using var adminClient = await LoginAsAdminAsync();

        var response = await adminClient.PutAsJsonAsync(
            $"/api/Admin/doctors/{doctor.DoctorId}/application-status",
            new { applicationStatus = 3 });

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.NoContent,
            $"Rejecting doctor failed: {body}");
    }

    [Fact]
    public async Task UpdateDoctorApplicationStatus_WhenStatusIsPending_ShouldReturnBadRequest()
    {
        var doctor = await CreatePendingDoctorAsync();

        using var adminClient = await LoginAsAdminAsync();

        var response = await adminClient.PutAsJsonAsync(
            $"/api/Admin/doctors/{doctor.DoctorId}/application-status",
            new { applicationStatus = 1 });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task UpdateDoctorApplicationStatus_WhenDoctorDoesNotExist_ShouldReturnNotFound()
    {
        using var adminClient = await LoginAsAdminAsync();

        var response = await adminClient.PutAsJsonAsync(
            $"/api/Admin/doctors/{int.MaxValue}/application-status",
            new { applicationStatus = 2 });

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [Fact]
    public async Task UpdateDoctorApplicationStatus_WhenAlreadyProcessed_ShouldReturnConflict()
    {
        var doctor = await CreatePendingDoctorAsync();

        using var adminClient = await LoginAsAdminAsync();

        var firstResponse = await adminClient.PutAsJsonAsync(
            $"/api/Admin/doctors/{doctor.DoctorId}/application-status",
            new { applicationStatus = 2 });

        Assert.Equal(
            HttpStatusCode.NoContent,
            firstResponse.StatusCode);

        var secondResponse = await adminClient.PutAsJsonAsync(
            $"/api/Admin/doctors/{doctor.DoctorId}/application-status",
            new { applicationStatus = 3 });

        Assert.Equal(
            HttpStatusCode.Conflict,
            secondResponse.StatusCode);
    }

    [Fact]
    public async Task GetAuditLogs_WithActionFilter_ShouldReturnMatchingLogs()
    {
        var patient = await CreatePatientAsync();

        using var adminClient = await LoginAsAdminAsync();

        var userId = await FindUserIdAsync(
            adminClient,
            patient.Email);

        var updateResponse = await adminClient.PutAsJsonAsync(
            $"/api/Admin/users/{userId}/status",
            new { isActive = false });

        Assert.Equal(
            HttpStatusCode.NoContent,
            updateResponse.StatusCode);

        var response = await adminClient.GetAsync(
            "/api/Admin/audit-logs?pageNumber=1&pageSize=100&action=UserStatusUpdated");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Getting audit logs failed: {body}");

        using var json = JsonDocument.Parse(body);

        var items = json.RootElement
            .GetProperty("items")
            .EnumerateArray()
            .ToList();

        Assert.Contains(
            items,
            item => item.GetProperty("action").GetString() == "UserStatusUpdated");
    }

    [Fact]
    public async Task GetAuditLogs_WithInvalidUserId_ShouldReturnBadRequest()
    {
        using var adminClient = await LoginAsAdminAsync();

        var response = await adminClient.GetAsync(
            "/api/Admin/audit-logs?pageNumber=1&pageSize=10&userId=0");

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    private async Task<TestPatient> CreatePatientAsync()
    {
        var email = NewEmail("patient");

        using var client = _factory.CreateClient();

        var registerResponse = await RegisterAsync(
            client,
            email);

        var registerBody =
            await registerResponse.Content.ReadAsStringAsync();

        Assert.True(
            registerResponse.StatusCode == HttpStatusCode.OK,
            $"Patient registration failed: {registerBody}");

        using var patientClient = await LoginAsync(email);

        var profileResponse = await patientClient.GetAsync(
            "/api/Patients/me");

        var profileBody =
            await profileResponse.Content.ReadAsStringAsync();

        Assert.True(
            profileResponse.StatusCode == HttpStatusCode.OK,
            $"Getting patient profile failed: {profileBody}");

        return new TestPatient(email);
    }

    private async Task<TestDoctor> CreatePendingDoctorAsync()
    {
        var email = NewEmail("doctor");
        var licenseNumber = $"LIC-{Guid.NewGuid():N}";

        using var client = _factory.CreateClient();

        var registerResponse = await RegisterAsync(
            client,
            email);

        var registerBody =
            await registerResponse.Content.ReadAsStringAsync();

        Assert.True(
            registerResponse.StatusCode == HttpStatusCode.OK,
            $"Doctor registration failed: {registerBody}");

        using var doctorClient = await LoginAsync(email);

        var profileResponse = await doctorClient.PostAsJsonAsync(
            "/api/Doctors/profile",
            new
            {
                specialization = "Cardiology",
                licenseNumber,
                qualification = "M.B.B.Ch",
                yearsOfExperience = 5,
                clinicAddress = "Cairo"
            });

        var profileBody =
            await profileResponse.Content.ReadAsStringAsync();

        Assert.True(
            profileResponse.StatusCode == HttpStatusCode.Created,
            $"Creating doctor profile failed: {profileBody}");

        using var json = JsonDocument.Parse(profileBody);

        var doctorId = json.RootElement
            .GetProperty("doctorId")
            .GetInt32();

        return new TestDoctor(email, doctorId);
    }

    private async Task<int> FindUserIdAsync(
        HttpClient adminClient,
        string email)
    {
        var response = await adminClient.GetAsync(
            "/api/Admin/users?pageNumber=1&pageSize=100");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Getting users failed: {body}");

        using var json = JsonDocument.Parse(body);

        var users = json.RootElement
            .GetProperty("items")
            .EnumerateArray();

        foreach (var user in users)
        {
            if (string.Equals(
                user.GetProperty("email").GetString(),
                email,
                StringComparison.OrdinalIgnoreCase))
            {
                return user.GetProperty("userId").GetInt32();
            }
        }

        throw new InvalidOperationException(
            $"Could not find user {email} in Admin users list.");
    }

    private async Task<HttpResponseMessage> RegisterAsync(
        HttpClient client,
        string email)
    {
        return await client.PostAsJsonAsync(
            "/api/Authentication/register",
            new
            {
                firstName = "Integration",
                lastName = "AdminTest",
                email,
                password = Password,
                confirmPassword = Password
            });
    }

    private async Task<HttpClient> LoginAsAdminAsync()
    {
        return await LoginAsync(
            AdminEmail,
            AdminPassword);
    }

    private async Task<HttpClient> LoginAsync(
        string email,
        string? password = null)
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/Authentication/login",
            new
            {
                email,
                password = password ?? Password
            });

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Login failed for {email}: {body}");

        using var json = JsonDocument.Parse(body);

        var token = json.RootElement
            .GetProperty("accessToken")
            .GetString();

        Assert.False(string.IsNullOrWhiteSpace(token));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return client;
    }

    private static string NewEmail(string prefix)
    {
        return $"admin.tests.{prefix}.{Guid.NewGuid():N}@example.test";
    }

    private sealed record TestPatient(string Email);

    private sealed record TestDoctor(
        string Email,
        int DoctorId);
}
