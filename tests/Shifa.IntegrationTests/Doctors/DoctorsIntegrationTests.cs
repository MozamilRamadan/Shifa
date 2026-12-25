
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Shifa.IntegrationTests.Infrastructure;

namespace Shifa.IntegrationTests.Doctors;

public class DoctorsIntegrationTests : IClassFixture<ShifaApiFactory>
{
    private readonly ShifaApiFactory _factory;
    private const string Password = "StrongPass123!";

    public DoctorsIntegrationTests(ShifaApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateProfile_AsPatient_ShouldReturnCreated()
    {
        var user = await CreatePatientAsync();
        using var client = await LoginAsync(user.Email);

        var response = await client.PostAsJsonAsync(
            "/api/Doctors/profile",
            NewDoctorProfile());

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.Created,
            $"Expected Created, received {(int)response.StatusCode}: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.True(json.RootElement.GetProperty("doctorId").GetInt32() > 0);
        Assert.Equal(
            "Cardiology",
            json.RootElement.GetProperty("specialization").GetString());
    }

    [Fact]
    public async Task CreateProfile_WhenProfileAlreadyExists_ShouldReturnConflict()
    {
        var doctor = await CreateDoctorAsync();
        using var client = await LoginAsync(doctor.Email);

        var response = await client.PostAsJsonAsync(
            "/api/Doctors/profile",
            NewDoctorProfile());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task GetMyProfile_AfterProfileCreation_ShouldReturnProfile()
    {
        var doctor = await CreateDoctorAsync();
        using var client = await LoginAsync(doctor.Email);

        var response = await client.GetAsync("/api/Doctors/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        Assert.Equal(
            doctor.DoctorId,
            json.RootElement.GetProperty("doctorId").GetInt32());

        Assert.Equal(
            "Cardiology",
            json.RootElement.GetProperty("specialization").GetString());
    }

    [Fact]
    public async Task GetMyProfile_WhenProfileDoesNotExist_ShouldReturnNotFound()
    {
        var patient = await CreatePatientAsync();
        using var client = await LoginAsync(patient.Email);

        var response = await client.GetAsync("/api/Doctors/me");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetMyProfile_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Doctors/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdateMyProfile_AsApprovedDoctor_ShouldReturnUpdatedProfile()
    {
        var doctor = await CreateDoctorAsync();
        using var client = await LoginAsync(doctor.Email);

        var response = await client.PutAsJsonAsync(
            "/api/Doctors/me",
            new
            {
                specialization = "Neurology",
                licenseNumber = doctor.LicenseNumber,
                qualification = "M.D.",
                yearsOfExperience = 8,
                clinicAddress = "Alexandria"
            });

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Updating doctor profile failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.Equal(
            "Neurology",
            json.RootElement.GetProperty("specialization").GetString());

        Assert.Equal(
            "Alexandria",
            json.RootElement.GetProperty("clinicAddress").GetString());
    }

    [Fact]
    public async Task UpdateMyProfile_AsPatient_ShouldReturnForbidden()
    {
        var patient = await CreatePatientAsync();
        using var client = await LoginAsync(patient.Email);

        var response = await client.PutAsJsonAsync(
            "/api/Doctors/me",
            new
            {
                specialization = "Neurology",
                licenseNumber = "LIC-PATIENT-001",
                qualification = "M.D.",
                yearsOfExperience = 5,
                clinicAddress = "Cairo"
            });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateMyProfile_WithAnotherDoctorsLicense_ShouldReturnConflict()
    {
        var firstDoctor = await CreateDoctorAsync();
        var secondDoctor = await CreateDoctorAsync();

        using var client = await LoginAsync(firstDoctor.Email);

        var response = await client.PutAsJsonAsync(
            "/api/Doctors/me",
            new
            {
                specialization = "Neurology",
                licenseNumber = secondDoctor.LicenseNumber,
                qualification = "M.D.",
                yearsOfExperience = 8,
                clinicAddress = "Cairo"
            });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Search_AsPatient_ShouldReturnDoctors()
    {
        var doctor = await CreateDoctorAsync();

        var patient = await CreatePatientAsync();
        using var client = await LoginAsync(patient.Email);

        var searchTerm = Uri.EscapeDataString(doctor.FullName);

        var response = await client.GetAsync(
            $"/api/Doctors?searchTerm={searchTerm}&pageNumber=1&pageSize=10");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Doctor search failed: {body}");

        using var json = JsonDocument.Parse(body);

        var items = json.RootElement.GetProperty("items");

        Assert.Contains(
            items.EnumerateArray(),
            item => item.GetProperty("doctorId").GetInt32() == doctor.DoctorId);
    }

    [Fact]
    public async Task Search_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Doctors");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<TestDoctor> CreateDoctorAsync()
    {
        var email = NewEmail("doctor");
        var licenseNumber = $"LIC-{Guid.NewGuid():N}";
        var firstName = $"Doctor{Guid.NewGuid():N}";

        using (var client = _factory.CreateClient())
        {
            var registerResponse = await RegisterAsync(
                client,
                email,
                firstName);

            Assert.True(
                registerResponse.StatusCode == HttpStatusCode.OK,
                $"Registration failed: {await registerResponse.Content.ReadAsStringAsync()}");
        }

        using var doctorClient = await LoginAsync(email);

        var profileResponse = await doctorClient.PostAsJsonAsync(
            "/api/Doctors/profile",
            NewDoctorProfile(licenseNumber));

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
            new { applicationStatus = 2 });

        var approvalBody = await approvalResponse.Content.ReadAsStringAsync();

        Assert.True(
            approvalResponse.StatusCode == HttpStatusCode.NoContent,
            $"Approving doctor failed: {approvalBody}");

        return new TestDoctor(
            email,
            doctorId,
            licenseNumber,
            $"{firstName} Test");
    }

    private async Task<TestPatient> CreatePatientAsync()
    {
        var email = NewEmail("patient");

        using var client = _factory.CreateClient();

        var registerResponse = await RegisterAsync(client, email);

        Assert.True(
            registerResponse.StatusCode == HttpStatusCode.OK,
            $"Registration failed: {await registerResponse.Content.ReadAsStringAsync()}");

        using var patientClient = await LoginAsync(email);

        var profileResponse = await patientClient.GetAsync("/api/Patients/me");
        var profileBody = await profileResponse.Content.ReadAsStringAsync();

        Assert.True(
            profileResponse.StatusCode == HttpStatusCode.OK,
            $"Getting patient profile failed: {profileBody}");

        using var json = JsonDocument.Parse(profileBody);

        var patientId = json.RootElement
            .GetProperty("patientId")
            .GetInt32();

        return new TestPatient(email, patientId);
    }

    private static object NewDoctorProfile(string? licenseNumber = null)
    {
        return new
        {
            specialization = "Cardiology",
            licenseNumber = licenseNumber ?? $"LIC-{Guid.NewGuid():N}",
            qualification = "M.B.B.Ch",
            yearsOfExperience = 5,
            clinicAddress = "Cairo"
        };
    }

    private async Task<HttpResponseMessage> RegisterAsync(
        HttpClient client,
        string email,
        string firstName = "Integration")
    {
        return await client.PostAsJsonAsync(
            "/api/Authentication/register",
            new
            {
                firstName,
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
        return $"doctors.{prefix}.{Guid.NewGuid():N}@example.test";
    }

    private sealed record TestDoctor(
        string Email,
        int DoctorId,
        string LicenseNumber,
        string FullName);

    private sealed record TestPatient(
        string Email,
        int PatientId);
}
