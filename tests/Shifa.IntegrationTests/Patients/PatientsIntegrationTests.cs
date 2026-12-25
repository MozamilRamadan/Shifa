
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Shifa.IntegrationTests.Infrastructure;

namespace Shifa.IntegrationTests.Patients;

public class PatientsIntegrationTests : IClassFixture<ShifaApiFactory>
{
    private readonly ShifaApiFactory _factory;

    private const string Password = "StrongPass123!";

    public PatientsIntegrationTests(ShifaApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetMyProfile_AsPatient_ShouldReturnProfile()
    {
        var patient = await CreatePatientAsync();
        using var client = await LoginAsync(patient.Email);

        var response = await client.GetAsync("/api/Patients/me");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Getting patient profile failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.Equal(
            patient.PatientId,
            json.RootElement.GetProperty("patientId").GetInt32());
    }

    [Fact]
    public async Task GetMyProfile_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Patients/me");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task GetById_AsOwner_ShouldReturnProfile()
    {
        var patient = await CreatePatientAsync();
        using var client = await LoginAsync(patient.Email);

        var response = await client.GetAsync(
            $"/api/Patients/{patient.PatientId}");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Getting patient by ID failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.Equal(
            patient.PatientId,
            json.RootElement.GetProperty("patientId").GetInt32());
    }

    [Fact]
    public async Task GetById_AsAnotherPatient_ShouldReturnForbidden()
    {
        var firstPatient = await CreatePatientAsync();
        var secondPatient = await CreatePatientAsync();

        using var client = await LoginAsync(secondPatient.Email);

        var response = await client.GetAsync(
            $"/api/Patients/{firstPatient.PatientId}");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Fact]
    public async Task GetById_AsAdmin_ShouldReturnProfile()
    {
        var patient = await CreatePatientAsync();

        using var client = await LoginAsync(
            "integration.admin@shifa.local",
            "TestAdmin123");

        var response = await client.GetAsync(
            $"/api/Patients/{patient.PatientId}");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Admin getting patient failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.Equal(
            patient.PatientId,
            json.RootElement.GetProperty("patientId").GetInt32());
    }

    [Fact]
    public async Task GetById_WhenPatientDoesNotExist_AsAdmin_ShouldReturnNotFound()
    {
        using var client = await LoginAsync(
            "integration.admin@shifa.local",
            "TestAdmin123");

        var response = await client.GetAsync(
            $"/api/Patients/{int.MaxValue}");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [Fact]
    public async Task UpdateMyProfile_WithValidData_ShouldReturnUpdatedProfile()
    {
        var patient = await CreatePatientAsync();
        using var client = await LoginAsync(patient.Email);

        var response = await client.PutAsJsonAsync(
            "/api/Patients/me",
            new
            {
                dateOfBirth = "1990-05-20",
                gender = "Male",
                bloodType = "O+",
                address = "Cairo, Egypt",
                emergencyContactName = "Integration Contact",
                emergencyContactPhone = "+201001234567"
            });

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Updating patient profile failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.Equal(
            patient.PatientId,
            json.RootElement.GetProperty("patientId").GetInt32());

        Assert.Equal(
            "1990-05-20",
            json.RootElement.GetProperty("dateOfBirth").GetString());

        Assert.Equal(
            "Male",
            json.RootElement.GetProperty("gender").GetString());

        Assert.Equal(
            "O+",
            json.RootElement.GetProperty("bloodType").GetString());

        Assert.Equal(
            "Cairo, Egypt",
            json.RootElement.GetProperty("address").GetString());

        Assert.Equal(
            "Integration Contact",
            json.RootElement.GetProperty("emergencyContactName").GetString());

        Assert.Equal(
            "+201001234567",
            json.RootElement.GetProperty("emergencyContactPhone").GetString());
    }

    [Fact]
    public async Task UpdateMyProfile_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            "/api/Patients/me",
            new
            {
                address = "Cairo"
            });

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task UpdateMyProfile_WithFutureDateOfBirth_ShouldReturnBadRequest()
    {
        var patient = await CreatePatientAsync();
        using var client = await LoginAsync(patient.Email);

        var response = await client.PutAsJsonAsync(
            "/api/Patients/me",
            new
            {
                dateOfBirth = DateOnly.FromDateTime(
                    DateTime.UtcNow.AddDays(1))
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task UpdateMyProfile_WithInvalidPhone_ShouldReturnBadRequest()
    {
        var patient = await CreatePatientAsync();
        using var client = await LoginAsync(patient.Email);

        var response = await client.PutAsJsonAsync(
            "/api/Patients/me",
            new
            {
                emergencyContactPhone = "not-a-phone"
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    private async Task<TestPatient> CreatePatientAsync()
    {
        var email = NewEmail();

        using (var client = _factory.CreateClient())
        {
            var registerResponse = await client.PostAsJsonAsync(
                "/api/Authentication/register",
                new
                {
                    firstName = "Integration",
                    lastName = "Patient",
                    email,
                    password = Password,
                    confirmPassword = Password
                });

            var registerBody =
                await registerResponse.Content.ReadAsStringAsync();

            Assert.True(
                registerResponse.StatusCode == HttpStatusCode.OK,
                $"Patient registration failed: {registerBody}");
        }

        using var patientClient = await LoginAsync(email);

        var profileResponse = await patientClient.GetAsync(
            "/api/Patients/me");

        var profileBody =
            await profileResponse.Content.ReadAsStringAsync();

        Assert.True(
            profileResponse.StatusCode == HttpStatusCode.OK,
            $"Getting patient profile failed: {profileBody}");

        using var json = JsonDocument.Parse(profileBody);

        var patientId = json.RootElement
            .GetProperty("patientId")
            .GetInt32();

        return new TestPatient(email, patientId);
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

    private static string NewEmail()
    {
        return $"patients.{Guid.NewGuid():N}@example.test";
    }

    private sealed record TestPatient(
        string Email,
        int PatientId);
}
