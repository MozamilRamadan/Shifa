
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Shifa.IntegrationTests.Infrastructure;

namespace Shifa.IntegrationTests.MedicalRecords;

public class MedicalRecordsIntegrationTests : IClassFixture<ShifaApiFactory>
{
    private readonly ShifaApiFactory _factory;

    private const string Password = "StrongPass123!";

    public MedicalRecordsIntegrationTests(ShifaApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateMedicalRecord_AsApprovedDoctorWithPermission_ShouldReturnCreated()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        await GrantPermissionAsync(doctor.Email, patient);

        using var client = await LoginAsync(doctor.Email);

        var response = await client.PostAsJsonAsync(
            "/api/MedicalRecords",
            NewMedicalRecordRequest(patient.PatientId));

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.Created,
            $"Creating medical record failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.True(json.RootElement.GetProperty("id").GetInt32() > 0);
    }

    [Fact]
    public async Task CreateMedicalRecord_AsPatient_ShouldReturnForbidden()
    {
        var patient = await CreatePatientAsync();

        using var client = await LoginAsync(patient.Email);

        var response = await client.PostAsJsonAsync(
            "/api/MedicalRecords",
            NewMedicalRecordRequest(patient.PatientId));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateMedicalRecord_WithoutPatientPermission_ShouldReturnForbidden()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        using var client = await LoginAsync(doctor.Email);

        var response = await client.PostAsJsonAsync(
            "/api/MedicalRecords",
            NewMedicalRecordRequest(patient.PatientId));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateMedicalRecord_WhenPatientDoesNotExist_ShouldReturnNotFound()
    {
        var doctor = await CreateApprovedDoctorAsync();

        using var client = await LoginAsync(doctor.Email);

        var response = await client.PostAsJsonAsync(
            "/api/MedicalRecords",
            NewMedicalRecordRequest(int.MaxValue));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetPatientRecords_AsOwner_ShouldReturnRecords()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        await GrantPermissionAsync(doctor.Email, patient);

        var recordId = await CreateMedicalRecordAsync(
            doctor.Email,
            patient.PatientId);

        using var client = await LoginAsync(patient.Email);

        var response = await client.GetAsync(
            $"/api/MedicalRecords/patient/{patient.PatientId}");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Getting patient records failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.True(
            json.RootElement.GetProperty("totalCount").GetInt32() >= 1);

        var data = json.RootElement.GetProperty("data");

        Assert.Contains(
            data.EnumerateArray(),
            item => item.GetProperty("id").GetInt32() == recordId);
    }

    [Fact]
    public async Task GetPatientRecords_AsDoctorWithPermission_ShouldReturnRecords()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        await GrantPermissionAsync(doctor.Email, patient);

        var recordId = await CreateMedicalRecordAsync(
            doctor.Email,
            patient.PatientId);

        using var client = await LoginAsync(doctor.Email);

        var response = await client.GetAsync(
            $"/api/MedicalRecords/patient/{patient.PatientId}");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Doctor getting patient records failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.Contains(
            json.RootElement.GetProperty("data").EnumerateArray(),
            item => item.GetProperty("id").GetInt32() == recordId);
    }

    [Fact]
    public async Task GetPatientRecords_AsDoctorWithoutPermission_ShouldReturnForbidden()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        using var client = await LoginAsync(doctor.Email);

        var response = await client.GetAsync(
            $"/api/MedicalRecords/patient/{patient.PatientId}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetMedicalRecord_AsOwner_ShouldReturnRecord()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        await GrantPermissionAsync(doctor.Email, patient);

        var recordId = await CreateMedicalRecordAsync(
            doctor.Email,
            patient.PatientId);

        using var client = await LoginAsync(patient.Email);

        var response = await client.GetAsync(
            $"/api/MedicalRecords/{recordId}");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Getting medical record failed: {body}");

        using var json = JsonDocument.Parse(body);

        Assert.Equal(
            recordId,
            json.RootElement.GetProperty("id").GetInt32());

        Assert.Equal(
            patient.PatientId,
            json.RootElement.GetProperty("patientId").GetInt32());

        Assert.Equal(
            "Integration Medical Record",
            json.RootElement.GetProperty("title").GetString());
    }

    [Fact]
    public async Task GetMedicalRecord_AsAnotherPatient_ShouldReturnForbidden()
    {
        var patient = await CreatePatientAsync();
        var anotherPatient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        await GrantPermissionAsync(doctor.Email, patient);

        var recordId = await CreateMedicalRecordAsync(
            doctor.Email,
            patient.PatientId);

        using var client = await LoginAsync(anotherPatient.Email);

        var response = await client.GetAsync(
            $"/api/MedicalRecords/{recordId}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetMedicalRecord_AsDoctorWithoutPermission_ShouldReturnForbidden()
    {
        var patient = await CreatePatientAsync();
        var recordOwnerDoctor = await CreateApprovedDoctorAsync();
        var anotherDoctor = await CreateApprovedDoctorAsync();

        await GrantPermissionAsync(recordOwnerDoctor.Email, patient);

        var recordId = await CreateMedicalRecordAsync(
            recordOwnerDoctor.Email,
            patient.PatientId);

        using var client = await LoginAsync(anotherDoctor.Email);

        var response = await client.GetAsync(
            $"/api/MedicalRecords/{recordId}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetMedicalRecord_WhenRecordDoesNotExist_ShouldReturnNotFound()
    {
        var patient = await CreatePatientAsync();

        using var client = await LoginAsync(patient.Email);

        var response = await client.GetAsync(
            $"/api/MedicalRecords/{int.MaxValue}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetPatientRecords_WithInvalidPageNumber_ShouldReturnBadRequest()
    {
        var patient = await CreatePatientAsync();

        using var client = await LoginAsync(patient.Email);

        var response = await client.GetAsync(
            $"/api/MedicalRecords/patient/{patient.PatientId}?pageNumber=0&pageSize=10");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetPatientRecords_WithPageSizeAboveMaximum_ShouldReturnBadRequest()
    {
        var patient = await CreatePatientAsync();

        using var client = await LoginAsync(patient.Email);

        var response = await client.GetAsync(
            $"/api/MedicalRecords/patient/{patient.PatientId}?pageNumber=1&pageSize=101");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UploadMedicalFile_WithoutFile_ShouldReturnBadRequest()
    {
        var doctor = await CreateApprovedDoctorAsync();

        using var client = await LoginAsync(doctor.Email);

        var response = await client.PostAsync(
            "/api/MedicalFiles/record/1",
            null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UploadMedicalFile_WithUnsupportedExtension_ShouldReturnBadRequest()
    {
        var setup = await CreateRecordWithPermissionAsync();

        using var client = await LoginAsync(setup.Doctor.Email);

        using var content = CreateFileContent(
            "document.txt",
            "text/plain",
            System.Text.Encoding.UTF8.GetBytes("Not a medical file"));

        var response = await client.PostAsync(
            $"/api/MedicalFiles/record/{setup.RecordId}",
            content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UploadMedicalFile_WithInvalidPdfSignature_ShouldReturnBadRequest()
    {
        var setup = await CreateRecordWithPermissionAsync();

        using var client = await LoginAsync(setup.Doctor.Email);

        using var content = CreateFileContent(
            "document.pdf",
            "application/pdf",
            System.Text.Encoding.UTF8.GetBytes("This is not a PDF"));

        var response = await client.PostAsync(
            $"/api/MedicalFiles/record/{setup.RecordId}",
            content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task DownloadMedicalFile_WhenFileDoesNotExist_ShouldReturnNotFound()
    {
        var doctor = await CreateApprovedDoctorAsync();

        using var client = await LoginAsync(doctor.Email);

        var response = await client.GetAsync(
            $"/api/MedicalFiles/{int.MaxValue}/download");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteMedicalFile_WhenFileDoesNotExist_ShouldReturnNotFound()
    {
        var doctor = await CreateApprovedDoctorAsync();

        using var client = await LoginAsync(doctor.Email);

        var response = await client.DeleteAsync(
            $"/api/MedicalFiles/{int.MaxValue}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MedicalFiles_AsPatient_ShouldReturnForbidden()
    {
        var patient = await CreatePatientAsync();

        using var client = await LoginAsync(patient.Email);

        var response = await client.GetAsync(
            "/api/MedicalFiles/1/download");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task MedicalFiles_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync(
            "/api/MedicalFiles/1/download");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<TestPatient> CreatePatientAsync()
    {
        var email = NewEmail("patient");

        using (var client = _factory.CreateClient())
        {
            var registerResponse = await RegisterAsync(client, email);

            var body = await registerResponse.Content.ReadAsStringAsync();

            Assert.True(
                registerResponse.StatusCode == HttpStatusCode.OK,
                $"Patient registration failed: {body}");
        }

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

        return new TestPatient(email, patientId);
    }

    private async Task<TestDoctor> CreateApprovedDoctorAsync()
    {
        var email = NewEmail("doctor");

        using (var client = _factory.CreateClient())
        {
            var registerResponse = await RegisterAsync(client, email);

            var body = await registerResponse.Content.ReadAsStringAsync();

            Assert.True(
                registerResponse.StatusCode == HttpStatusCode.OK,
                $"Doctor registration failed: {body}");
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
            new { applicationStatus = 2 });

        var approvalBody = await approvalResponse.Content.ReadAsStringAsync();

        Assert.True(
            approvalResponse.StatusCode == HttpStatusCode.NoContent,
            $"Approving doctor failed: {approvalBody}");

        return new TestDoctor(email, doctorId);
    }

    private async Task GrantPermissionAsync(
        string doctorEmail,
        TestPatient patient)
    {
        using var doctorClient = await LoginAsync(doctorEmail);

        var createResponse = await doctorClient.PostAsync(
            $"/api/Permissions?patientId={patient.PatientId}&reason=MedicalRecordIntegrationTest",
            null);

        var createBody = await createResponse.Content.ReadAsStringAsync();

        Assert.True(
            createResponse.StatusCode == HttpStatusCode.Created,
            $"Creating permission request failed: {createBody}");

        using var json = JsonDocument.Parse(createBody);

        var requestId = json.RootElement
            .GetProperty("id")
            .GetInt32();

        using var patientClient = await LoginAsync(patient.Email);

        var approveResponse = await patientClient.PutAsync(
            $"/api/Permissions/{requestId}/respond?approve=true",
            null);

        var approveBody = await approveResponse.Content.ReadAsStringAsync();

        Assert.True(
            approveResponse.StatusCode == HttpStatusCode.OK,
            $"Approving permission request failed: {approveBody}");
    }

    private async Task<int> CreateMedicalRecordAsync(
        string doctorEmail,
        int patientId)
    {
        using var client = await LoginAsync(doctorEmail);

        var response = await client.PostAsJsonAsync(
            "/api/MedicalRecords",
            NewMedicalRecordRequest(patientId));

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.Created,
            $"Creating medical record failed: {body}");

        using var json = JsonDocument.Parse(body);

        return json.RootElement.GetProperty("id").GetInt32();
    }

    private async Task<RecordSetup> CreateRecordWithPermissionAsync()
    {
        var patient = await CreatePatientAsync();
        var doctor = await CreateApprovedDoctorAsync();

        await GrantPermissionAsync(doctor.Email, patient);

        var recordId = await CreateMedicalRecordAsync(
            doctor.Email,
            patient.PatientId);

        return new RecordSetup(patient, doctor, recordId);
    }

    private static object NewMedicalRecordRequest(int patientId)
    {
        return new
        {
            patientId,
            title = "Integration Medical Record",
            diagnosis = "Integration test diagnosis",
            description = "Medical record created by integration tests.",
            treatment = "Integration test treatment",
            prescription = "Integration test prescription"
        };
    }

    private static MultipartFormDataContent CreateFileContent(
        string fileName,
        string contentType,
        byte[] bytes)
    {
        var content = new MultipartFormDataContent();

        var fileContent = new ByteArrayContent(bytes);

        fileContent.Headers.ContentType =
            new MediaTypeHeaderValue(contentType);

        content.Add(fileContent, "file", fileName);

        return content;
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
        return $"medicalrecords.{prefix}.{Guid.NewGuid():N}@example.test";
    }

    private sealed record TestPatient(
        string Email,
        int PatientId);

    private sealed record TestDoctor(
        string Email,
        int DoctorId);

    private sealed record RecordSetup(
        TestPatient Patient,
        TestDoctor Doctor,
        int RecordId);
}
