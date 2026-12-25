
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shifa.Infrastructure.Persistence;
using Shifa.IntegrationTests.Infrastructure;

namespace Shifa.IntegrationTests.Appointments;

public class AppointmentsIntegrationTests
{
    private const string Password = "StrongPass123!";

    [Fact]
    public async Task CreateAppointment_AsPatient_ShouldReturnCreated()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var patient = await RegisterPatientAsync(client);
        var doctor = await CreateDoctorAsync(factory, client, approve: true);

        await LoginAsync(client, patient.Email);

        var response = await client.PostAsJsonAsync(
            "/api/Appointments",
            CreateAppointmentRequest(doctor.DoctorId));

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.Created,
            $"Appointment creation failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.True(
            json.RootElement.GetProperty("id").GetInt32() > 0);
    }

    [Fact]
    public async Task CreateAppointment_WhenDoctorIsNotApproved_ShouldReturnConflict()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var patient = await RegisterPatientAsync(client);
        var doctor = await CreateDoctorAsync(factory, client, approve: false);

        await LoginAsync(client, patient.Email);

        var response = await client.PostAsJsonAsync(
            "/api/Appointments",
            CreateAppointmentRequest(doctor.DoctorId));

        Assert.Equal(
            HttpStatusCode.Conflict,
            response.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_WhenAppointmentOverlaps_ShouldReturnConflict()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var patient1 = await RegisterPatientAsync(client);
        var patient2 = await RegisterPatientAsync(client);
        var doctor = await CreateDoctorAsync(factory, client, approve: true);

        var startAt = DateTime.UtcNow.AddDays(3);
        var endAt = startAt.AddMinutes(30);

        await LoginAsync(client, patient1.Email);

        var firstResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            new
            {
                doctorId = doctor.DoctorId,
                startAt,
                endAt,
                reason = "First appointment"
            });

        var firstBody = await firstResponse.Content.ReadAsStringAsync();

        Assert.True(
            firstResponse.StatusCode == HttpStatusCode.Created,
            $"First appointment failed: {firstBody}");

        await LoginAsync(client, patient2.Email);

        var secondResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            new
            {
                doctorId = doctor.DoctorId,
                startAt = startAt.AddMinutes(15),
                endAt = endAt.AddMinutes(15),
                reason = "Overlapping appointment"
            });

        Assert.Equal(
            HttpStatusCode.Conflict,
            secondResponse.StatusCode);
    }

    [Fact]
    public async Task GetMyPatientAppointments_AfterBooking_ShouldReturnAppointment()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var patient = await RegisterPatientAsync(client);
        var doctor = await CreateDoctorAsync(factory, client, approve: true);

        await LoginAsync(client, patient.Email);

        var createResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            CreateAppointmentRequest(doctor.DoctorId));

        var createBody = await createResponse.Content.ReadAsStringAsync();

        Assert.True(
            createResponse.StatusCode == HttpStatusCode.Created,
            $"Appointment creation failed: {createBody}");

        var response = await client.GetAsync(
            "/api/Appointments/my-patient-appointments");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Patient appointments failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.True(
            json.RootElement.GetProperty("totalCount").GetInt32() >= 1);

        Assert.NotEmpty(
            json.RootElement.GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task GetMyDoctorAppointments_AfterBooking_ShouldReturnAppointment()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var patient = await RegisterPatientAsync(client);
        var doctor = await CreateDoctorAsync(factory, client, approve: true);

        await LoginAsync(client, patient.Email);

        var createResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            CreateAppointmentRequest(doctor.DoctorId));

        var createBody = await createResponse.Content.ReadAsStringAsync();

        Assert.True(
            createResponse.StatusCode == HttpStatusCode.Created,
            $"Appointment creation failed: {createBody}");

        await LoginAsync(client, doctor.Email);

        var response = await client.GetAsync(
            "/api/Appointments/my-doctor-appointments");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Doctor appointments failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.True(
            json.RootElement.GetProperty("totalCount").GetInt32() >= 1);
    }

    [Fact]
    public async Task Doctor_CanConfirmPendingAppointment()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var patient = await RegisterPatientAsync(client);
        var doctor = await CreateDoctorAsync(factory, client, approve: true);

        await LoginAsync(client, patient.Email);

        var createResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            CreateAppointmentRequest(doctor.DoctorId));

        var createBody = await createResponse.Content.ReadAsStringAsync();

        Assert.True(
            createResponse.StatusCode == HttpStatusCode.Created,
            $"Appointment creation failed: {createBody}");

        using var createJson = JsonDocument.Parse(createBody);

        var appointmentId = createJson.RootElement
            .GetProperty("id")
            .GetInt32();

        await LoginAsync(client, doctor.Email);

        var response = await client.PutAsJsonAsync(
            $"/api/Appointments/{appointmentId}/status",
            new
            {
                status = "Confirmed",
                notes = "Confirmed by integration test"
            });

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Appointment confirmation failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.Equal(
            "Confirmed",
            json.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Patient_CannotUpdateAppointmentStatus()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var patient = await RegisterPatientAsync(client);
        var doctor = await CreateDoctorAsync(factory, client, approve: true);

        await LoginAsync(client, patient.Email);

        var createResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            CreateAppointmentRequest(doctor.DoctorId));

        var createBody = await createResponse.Content.ReadAsStringAsync();

        Assert.True(
            createResponse.StatusCode == HttpStatusCode.Created,
            $"Appointment creation failed: {createBody}");

        using var json = JsonDocument.Parse(createBody);

        var appointmentId = json.RootElement
            .GetProperty("id")
            .GetInt32();

        var response = await client.PutAsJsonAsync(
            $"/api/Appointments/{appointmentId}/status",
            new { status = "Confirmed" });

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Fact]
    public async Task Doctor_CannotCompleteAppointmentBeforeScheduledEnd()
    {
        using var factory = new ShifaApiFactory();
        using var client = factory.CreateClient();

        var patient = await RegisterPatientAsync(client);
        var doctor = await CreateDoctorAsync(factory, client, approve: true);

        await LoginAsync(client, patient.Email);

        var createResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            CreateAppointmentRequest(doctor.DoctorId));

        var createBody = await createResponse.Content.ReadAsStringAsync();

        Assert.True(
            createResponse.StatusCode == HttpStatusCode.Created,
            $"Appointment creation failed: {createBody}");

        using var json = JsonDocument.Parse(createBody);

        var appointmentId = json.RootElement
            .GetProperty("id")
            .GetInt32();

        await LoginAsync(client, doctor.Email);

        var confirmResponse = await client.PutAsJsonAsync(
            $"/api/Appointments/{appointmentId}/status",
            new { status = "Confirmed" });

        var confirmBody = await confirmResponse.Content.ReadAsStringAsync();

        Assert.True(
            confirmResponse.StatusCode == HttpStatusCode.OK,
            $"Appointment confirmation failed: {confirmBody}");

        var completeResponse = await client.PutAsJsonAsync(
            $"/api/Appointments/{appointmentId}/status",
            new { status = "Completed" });

        Assert.Equal(
            HttpStatusCode.Conflict,
            completeResponse.StatusCode);
    }

    private static object CreateAppointmentRequest(int doctorId)
    {
        var startAt = DateTime.UtcNow.AddDays(3);

        return new
        {
            doctorId,
            startAt,
            endAt = startAt.AddMinutes(30),
            reason = "Integration test appointment"
        };
    }

    private static async Task<RegisteredUser> RegisterPatientAsync(
        HttpClient client)
    {
        var email = $"appointment.{Guid.NewGuid():N}@example.test";

        var response = await client.PostAsJsonAsync(
            "/api/Authentication/register",
            new
            {
                firstName = "Integration",
                lastName = "Patient",
                email,
                password = Password,
                confirmPassword = Password
            });

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Patient registration failed: {body}");

        using var json = JsonDocument.Parse(body);

        return new RegisteredUser(
            email,
            json.RootElement.GetProperty("userId").GetInt32());
    }

    private static async Task<RegisteredUser> CreateDoctorAsync(
        ShifaApiFactory factory,
        HttpClient client,
        bool approve)
    {
        var doctor = await RegisterPatientAsync(client);

        await LoginAsync(client, doctor.Email);

        var profileResponse = await client.PostAsJsonAsync(
            "/api/Doctors/profile",
            new
            {
                specialization = "Cardiology",
                licenseNumber = $"LIC-{Guid.NewGuid():N}",
                qualification = "M.B.B.Ch",
                yearsOfExperience = 5,
                clinicAddress = "Integration Test Clinic"
            });

        var profileBody = await profileResponse.Content.ReadAsStringAsync();

        Assert.True(
            profileResponse.StatusCode == HttpStatusCode.Created,
            $"Doctor profile creation failed: {profileBody}");

        int doctorId;

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<ShifaDbContext>();

            doctorId = await db.Doctors
                .Where(d => d.UserId == doctor.UserId)
                .Select(d => d.Id)
                .SingleAsync();
        }

        if (approve)
        {
            await LoginAsAdminAsync(client);

            var approvalResponse = await client.PutAsJsonAsync(
                $"/api/Admin/doctors/{doctorId}/application-status",
                new { applicationStatus = 2 });

            var approvalBody =
                await approvalResponse.Content.ReadAsStringAsync();

            Assert.True(
                approvalResponse.StatusCode == HttpStatusCode.NoContent,
                $"Doctor approval failed: {approvalBody}");
        }

        return doctor with { DoctorId = doctorId };
    }

    private static async Task LoginAsync(
        HttpClient client,
        string email)
    {
        var response = await client.PostAsJsonAsync(
            "/api/Authentication/login",
            new
            {
                email,
                password = Password
            });

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Login failed for {email}: {body}");

        using var json = JsonDocument.Parse(body);

        var accessToken = json.RootElement
            .GetProperty("accessToken")
            .GetString();

        Assert.False(string.IsNullOrWhiteSpace(accessToken));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);
    }

    private static async Task LoginAsAdminAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/Authentication/login",
            new
            {
                email = "integration.admin@shifa.local",
                password = "TestAdmin123"
            });

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Admin login failed: {body}");

        using var json = JsonDocument.Parse(body);

        var accessToken = json.RootElement
            .GetProperty("accessToken")
            .GetString();

        Assert.False(string.IsNullOrWhiteSpace(accessToken));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);
    }

    private sealed record RegisteredUser(
        string Email,
        int UserId,
        int DoctorId = 0);
}
