
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Shifa.IntegrationTests.Infrastructure;

namespace Shifa.IntegrationTests.Permissions;

public class PermissionsIntegrationTests : IClassFixture<ShifaApiFactory>
{
    private readonly ShifaApiFactory _factory;

    private const string Password = "StrongPass123!";

    public PermissionsIntegrationTests(ShifaApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreatePermissionRequest_AsDoctor_ShouldReturnCreated()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        using var client = await LoginAsync(doctor.Email);

        var response = await client.PostAsync(
            $"/api/Permissions?patientId={patient.PatientId}&reason=Medical%20consultation",
            null);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        Assert.True(json.RootElement.GetProperty("id").GetInt32() > 0);
        Assert.Equal(
            patient.PatientId,
            json.RootElement.GetProperty("patientId").GetInt32());
    }

    [Fact]
    public async Task CreatePermissionRequest_AsPatient_ShouldReturnForbidden()
    {
        var patient = await CreatePatientAsync();
        using var client = await LoginAsync(patient.Email);

        var response = await client.PostAsync(
            $"/api/Permissions?patientId={patient.PatientId}&reason=Test",
            null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreatePermissionRequest_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsync(
            "/api/Permissions?patientId=1&reason=Test",
            null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreatePermissionRequest_WhenPendingRequestExists_ShouldReturnConflict()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        using var client = await LoginAsync(doctor.Email);

        var firstResponse = await client.PostAsync(
            $"/api/Permissions?patientId={patient.PatientId}&reason=First",
            null);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var secondResponse = await client.PostAsync(
            $"/api/Permissions?patientId={patient.PatientId}&reason=Second",
            null);

        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    [Fact]
    public async Task GetMyRequests_AfterDoctorRequest_ShouldReturnPendingRequest()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        using (var doctorClient = await LoginAsync(doctor.Email))
        {
            var createResponse = await doctorClient.PostAsync(
                $"/api/Permissions?patientId={patient.PatientId}&reason=Consultation",
                null);

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        }

        using var patientClient = await LoginAsync(patient.Email);

        var response = await patientClient.GetAsync(
            "/api/Permissions/my-requests");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var data = json.RootElement.GetProperty("data");

        Assert.Contains(
            data.EnumerateArray(),
            item => item.GetProperty("status").GetString() == "Pending");
    }

    [Fact]
    public async Task RespondToPermissionRequest_Approve_ShouldReturnApproved()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        var requestId = await CreatePermissionRequestAsync(
            doctor.Email,
            patient.PatientId);

        using var patientClient = await LoginAsync(patient.Email);

        var response = await patientClient.PutAsync(
            $"/api/Permissions/{requestId}/respond?approve=true",
            null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        Assert.Equal(
            "Approved",
            json.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task RespondToPermissionRequest_Reject_ShouldReturnRejected()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        var requestId = await CreatePermissionRequestAsync(
            doctor.Email,
            patient.PatientId);

        using var patientClient = await LoginAsync(patient.Email);

        var response = await patientClient.PutAsync(
            $"/api/Permissions/{requestId}/respond?approve=false",
            null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        Assert.Equal(
            "Rejected",
            json.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task RespondToPermissionRequest_WhenAlreadyProcessed_ShouldReturnConflict()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        var requestId = await CreatePermissionRequestAsync(
            doctor.Email,
            patient.PatientId);

        using var patientClient = await LoginAsync(patient.Email);

        var firstResponse = await patientClient.PutAsync(
            $"/api/Permissions/{requestId}/respond?approve=true",
            null);

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);

        var secondResponse = await patientClient.PutAsync(
            $"/api/Permissions/{requestId}/respond?approve=false",
            null);

        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    [Fact]
    public async Task RevokePermission_AfterApproval_ShouldReturnRevoked()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        var requestId = await CreatePermissionRequestAsync(
            doctor.Email,
            patient.PatientId);

        using var patientClient = await LoginAsync(patient.Email);

        var approveResponse = await patientClient.PutAsync(
            $"/api/Permissions/{requestId}/respond?approve=true",
            null);

        Assert.Equal(HttpStatusCode.OK, approveResponse.StatusCode);

        var revokeResponse = await patientClient.PutAsync(
            $"/api/Permissions/{requestId}/revoke",
            null);

        Assert.Equal(HttpStatusCode.OK, revokeResponse.StatusCode);

        using var json = JsonDocument.Parse(
            await revokeResponse.Content.ReadAsStringAsync());

        Assert.Equal(
            "Revoked",
            json.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task GetMyApprovedPatients_AfterApproval_ShouldReturnPatient()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        var requestId = await CreatePermissionRequestAsync(
            doctor.Email,
            patient.PatientId);

        using (var patientClient = await LoginAsync(patient.Email))
        {
            var response = await patientClient.PutAsync(
                $"/api/Permissions/{requestId}/respond?approve=true",
                null);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        using var doctorClient = await LoginAsync(doctor.Email);

        var result = await doctorClient.GetAsync(
            "/api/Permissions/my-approved-patients");

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);

        using var json = JsonDocument.Parse(
            await result.Content.ReadAsStringAsync());

        var data = json.RootElement.GetProperty("data");

        Assert.Contains(
            data.EnumerateArray(),
            item => item.GetProperty("patientId").GetInt32() == patient.PatientId);
    }

    private async Task<int> CreatePermissionRequestAsync(
        string doctorEmail,
        int patientId)
    {
        using var client = await LoginAsync(doctorEmail);

        var response = await client.PostAsync(
            $"/api/Permissions?patientId={patientId}&reason=IntegrationTest",
            null);

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.Created,
            $"Creating permission request failed: {body}");

        using var json = JsonDocument.Parse(body);

        return json.RootElement.GetProperty("id").GetInt32();
    }

    private async Task<TestUser> CreatePatientAsync()
    {
        var email = NewEmail("patient");

        using var client = _factory.CreateClient();

        var registerResponse = await RegisterAsync(client, email);

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        using var patientClient = await LoginAsync(email);

        var profileResponse = await patientClient.GetAsync(
            "/api/Patients/me");

        var profileBody = await profileResponse.Content.ReadAsStringAsync();

        Assert.True(
            profileResponse.StatusCode == HttpStatusCode.OK,
            $"Getting patient profile failed: {profileBody}");

        using var json = JsonDocument.Parse(profileBody);

        var patientId = json.RootElement
    .GetProperty("patientId")
    .GetInt32();

        return new TestUser(email, patientId);
    }

    private async Task<TestUser> CreateApprovedDoctorAsync()
    {
        var email = NewEmail("doctor");

        using (var client = _factory.CreateClient())
        {
            var registerResponse = await RegisterAsync(client, email);

            Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
        }

        using var doctorClient = await LoginAsync(email);

        var profileResponse = await doctorClient.PostAsJsonAsync(
            "/api/Doctors/profile",
            new
            {
                specialization = "Cardiology",
                licenseNumber = $"LIC-{Guid.NewGuid():N}",
                qualification = "M.B.B.Ch",
                yearsOfExperience = 5,
                clinicAddress = "Cairo"
            });

        var profileBody = await profileResponse.Content.ReadAsStringAsync();

        Assert.True(
            profileResponse.StatusCode == HttpStatusCode.Created,
            $"Creating doctor profile failed: {profileBody}");

        using var profileJson = JsonDocument.Parse(profileBody);

        var doctorId = profileJson.RootElement
            .GetProperty("doctorId")
            .GetInt32();

        using var adminClient = await LoginAsync(
            "integration.admin@shifa.local",
            "TestAdmin123");

        var approvalResponse = await adminClient.PutAsJsonAsync(
            $"/api/Admin/doctors/{doctorId}/application-status",
            new
            {
                applicationStatus = 2
            });

        var approvalBody = await approvalResponse.Content.ReadAsStringAsync();

        Assert.True(
            approvalResponse.StatusCode == HttpStatusCode.NoContent,
            $"Approving doctor failed: {approvalBody}");

        return new TestUser(email, doctorId);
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
                lastName = "Test",
                email,
                password = Password,
                confirmPassword = Password
            });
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
        return $"permissions.{prefix}.{Guid.NewGuid():N}@example.test";
    }

    private sealed record TestUser(string Email, int PatientId);
}
