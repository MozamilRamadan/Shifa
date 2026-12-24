
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shifa.Application.DTOs.Patients;
using Shifa.Domain.Entities.Patients;
using Shifa.Infrastructure.Identity;
using Shifa.Infrastructure.Persistence;
using Shifa.Infrastructure.Repositories.Patients;

namespace Shifa.UnitTests.Patients;

public class PatientRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ShifaDbContext _context;
    private readonly PatientRepository _repository;

    public PatientRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ShifaDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ShifaDbContext(options);
        _context.Database.EnsureCreated();

        _repository = new PatientRepository(_context);
    }

    private async Task<ApplicationUser> CreateUserAsync(
        int userId)
    {
        var user = new ApplicationUser
        {
            Id = userId,
            UserName = $"patient{userId}",
            NormalizedUserName = $"PATIENT{userId}",
            Email = $"patient{userId}@test.com",
            NormalizedEmail = $"PATIENT{userId}@TEST.COM",
            FirstName = "Test",
            LastName = "Patient"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }

    private async Task<Patient> CreatePatientAsync(
        int userId,
        string address = "Cairo")
    {
        await CreateUserAsync(userId);

        var patient = new Patient
        {
            UserId = userId,
            DateOfBirth = new DateOnly(1995, 5, 10),
            Gender = "Male",
            BloodType = "O+",
            Address = address,
            EmergencyContactName = "Ahmed",
            EmergencyContactPhone = "01012345678"
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        return patient;
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnPatient_WhenPatientExists()
    {
        var patient = await CreatePatientAsync(1);

        var result = await _repository.GetByIdAsync(patient.Id);

        Assert.NotNull(result);
        Assert.Equal(patient.Id, result.PatientId);
        Assert.Equal(patient.DateOfBirth, result.DateOfBirth);
        Assert.Equal("Male", result.Gender);
        Assert.Equal("O+", result.BloodType);
        Assert.Equal("Cairo", result.Address);
        Assert.Equal("Ahmed", result.EmergencyContactName);
        Assert.Equal("01012345678", result.EmergencyContactPhone);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenPatientDoesNotExist()
    {
        var result = await _repository.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnPatient_WhenPatientExists()
    {
        var patient = await CreatePatientAsync(10);

        var result = await _repository.GetByUserIdAsync(10);

        Assert.NotNull(result);
        Assert.Equal(patient.Id, result.PatientId);
        Assert.Equal(patient.DateOfBirth, result.DateOfBirth);
        Assert.Equal(patient.Address, result.Address);
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnNull_WhenPatientDoesNotExist()
    {
        var result = await _repository.GetByUserIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldNotReturnDeletedPatient()
    {
        var patient = await CreatePatientAsync(20);

        patient.IsDeleted = true;
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(patient.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldNotReturnDeletedPatient()
    {
        var patient = await CreatePatientAsync(21);

        patient.IsDeleted = true;
        await _context.SaveChangesAsync();

        var result = await _repository.GetByUserIdAsync(21);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateAllFields_WhenPatientExists()
    {
        await CreatePatientAsync(30);

        var request = new UpdatePatientProfileRequest
        {
            DateOfBirth = new DateOnly(1990, 3, 15),
            Gender = "Female",
            BloodType = "A+",
            Address = "Alexandria",
            EmergencyContactName = "Mona",
            EmergencyContactPhone = "01112345678"
        };

        var result = await _repository.UpdateAsync(30, request);

        Assert.True(result);

        var updated = await _context.Patients
            .IgnoreQueryFilters()
            .SingleAsync(p => p.UserId == 30);

        Assert.Equal(request.DateOfBirth, updated.DateOfBirth);
        Assert.Equal(request.Gender, updated.Gender);
        Assert.Equal(request.BloodType, updated.BloodType);
        Assert.Equal(request.Address, updated.Address);
        Assert.Equal(request.EmergencyContactName, updated.EmergencyContactName);
        Assert.Equal(request.EmergencyContactPhone, updated.EmergencyContactPhone);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenPatientDoesNotExist()
    {
        var request = new UpdatePatientProfileRequest
        {
            Address = "Cairo"
        };

        var result = await _repository.UpdateAsync(999, request);

        Assert.False(result);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateOnlyProvidedFields()
    {
        var patient = await CreatePatientAsync(40);

        var request = new UpdatePatientProfileRequest
        {
            Address = "Giza"
        };

        var result = await _repository.UpdateAsync(40, request);

        Assert.True(result);

        var updated = await _context.Patients
            .SingleAsync(p => p.UserId == 40);

        Assert.Equal("Giza", updated.Address);
        Assert.Equal(patient.DateOfBirth, updated.DateOfBirth);
        Assert.Equal(patient.Gender, updated.Gender);
        Assert.Equal(patient.BloodType, updated.BloodType);
        Assert.Equal(patient.EmergencyContactName, updated.EmergencyContactName);
        Assert.Equal(patient.EmergencyContactPhone, updated.EmergencyContactPhone);
    }

    [Fact]
    public async Task UpdateAsync_ShouldNotClearFields_WhenRequestFieldsAreNull()
    {
        var patient = await CreatePatientAsync(50);

        var request = new UpdatePatientProfileRequest();

        var result = await _repository.UpdateAsync(50, request);

        Assert.True(result);

        var updated = await _context.Patients
            .SingleAsync(p => p.UserId == 50);

        Assert.Equal(patient.DateOfBirth, updated.DateOfBirth);
        Assert.Equal(patient.Gender, updated.Gender);
        Assert.Equal(patient.BloodType, updated.BloodType);
        Assert.Equal(patient.Address, updated.Address);
        Assert.Equal(patient.EmergencyContactName, updated.EmergencyContactName);
        Assert.Equal(patient.EmergencyContactPhone, updated.EmergencyContactPhone);
    }

    [Fact]
    public async Task UpdateAsync_ShouldNotUpdateDeletedPatient()
    {
        var patient = await CreatePatientAsync(60);

        patient.IsDeleted = true;
        await _context.SaveChangesAsync();

        var request = new UpdatePatientProfileRequest
        {
            Address = "Alexandria"
        };

        var result = await _repository.UpdateAsync(60, request);

        Assert.False(result);

        var deletedPatient = await _context.Patients
            .IgnoreQueryFilters()
            .SingleAsync(p => p.UserId == 60);

        Assert.Equal("Cairo", deletedPatient.Address);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
