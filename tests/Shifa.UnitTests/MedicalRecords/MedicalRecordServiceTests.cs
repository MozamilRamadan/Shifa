
using Moq;
using Shifa.Application.DTOs.MedicalRecords;
using Shifa.Application.Exceptions;
using Shifa.Application.Interfaces.MedicalRecords;
using Shifa.Application.Services.MedicalRecords;
using Shifa.Domain.Entities.MedicalRecords;

namespace Shifa.UnitTests.MedicalRecords;

public class MedicalRecordServiceTests
{
    private readonly Mock<IMedicalRecordRepository> _repository = new();
    private readonly MedicalRecordService _service;

    public MedicalRecordServiceTests()
    {
        _service = new MedicalRecordService(_repository.Object);
    }

    private static MedicalRecordDetailsResponse Details(int patientId = 20)
        => new()
        {
            Id = 1,
            PatientId = patientId,
            Title = "Consultation",
            Diagnosis = "Mild hypertension"
        };

    private static CreateMedicalRecordRequest ValidRequest()
        => new()
        {
            PatientId = 20,
            Title = "Consultation",
            Diagnosis = "Mild hypertension",
            Description = "Patient consultation",
            Treatment = "Lifestyle changes",
            Prescription = "Medication A"
        };

    [Fact]
    public async Task GetPatientIdByRecordIdAsync_ShouldReturnPatientId()
    {
        _repository.Setup(x => x.GetPatientIdByRecordIdAsync(1))
            .ReturnsAsync(20);

        var result = await _service.GetPatientIdByRecordIdAsync(1);

        Assert.Equal(20, result);
    }

    [Fact]
    public async Task GetPatientIdByRecordIdAsync_ShouldReturnNull_WhenRecordDoesNotExist()
    {
        _repository.Setup(x => x.GetPatientIdByRecordIdAsync(99))
            .ReturnsAsync((int?)null);

        var result = await _service.GetPatientIdByRecordIdAsync(99);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    public async Task GetPatientRecordsAsync_ShouldThrow_WhenPaginationIsInvalid(
        int pageNumber, int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _service.GetPatientRecordsAsync(
                20, 100, true, pageNumber, pageSize));
    }

    [Fact]
    public async Task GetPatientRecordsAsync_ShouldReturnPagedRecords_ForOwner()
    {
        var records = new List<MedicalRecordListItemResponse>
        {
            new() { Id = 1, Title = "Record 1" },
            new() { Id = 2, Title = "Record 2" }
        };

        _repository.Setup(x => x.GetPatientRecordsAsync(20, 1, 10))
            .ReturnsAsync(((IReadOnlyList<MedicalRecordListItemResponse>)records, 15));

        var result = await _service.GetPatientRecordsAsync(
            20, 100, true, 1, 10);

        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(15, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(2, result.Data.Count);

        _repository.Verify(
            x => x.GetDoctorIdByUserIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetPatientRecordsAsync_ShouldAllowDoctorWithActivePermission()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(100))
            .ReturnsAsync(5);

        _repository.Setup(x => x.HasActivePermissionAsync(20, 5))
            .ReturnsAsync(true);

        _repository.Setup(x => x.GetPatientRecordsAsync(20, 1, 10))
            .ReturnsAsync((
                (IReadOnlyList<MedicalRecordListItemResponse>)
                    new List<MedicalRecordListItemResponse>(),
                0));

        var result = await _service.GetPatientRecordsAsync(
            20, 100, false, 1, 10);

        Assert.Empty(result.Data);
        _repository.Verify(
            x => x.GetPatientRecordsAsync(20, 1, 10),
            Times.Once);
    }

    [Fact]
    public async Task GetPatientRecordsAsync_ShouldThrow_WhenUserIsNotDoctor()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(100))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.GetPatientRecordsAsync(
                20, 100, false, 1, 10));

        _repository.Verify(
            x => x.GetPatientRecordsAsync(
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetPatientRecordsAsync_ShouldThrow_WhenDoctorHasNoPermission()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(100))
            .ReturnsAsync(5);

        _repository.Setup(x => x.HasActivePermissionAsync(20, 5))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.GetPatientRecordsAsync(
                20, 100, false, 1, 10));

        _repository.Verify(
            x => x.GetPatientRecordsAsync(
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenRecordDoesNotExist()
    {
        _repository.Setup(x => x.GetDetailsByIdAsync(99))
            .ReturnsAsync((MedicalRecordDetailsResponse?)null);

        var result = await _service.GetByIdAsync(99, 100, true);

        Assert.Null(result);
        _repository.Verify(
            x => x.GetDoctorIdByUserIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnRecord_ForOwner()
    {
        var record = Details();

        _repository.Setup(x => x.GetDetailsByIdAsync(1))
            .ReturnsAsync(record);

        var result = await _service.GetByIdAsync(1, 100, true);

        Assert.Same(record, result);
        _repository.Verify(
            x => x.GetDoctorIdByUserIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldAllowDoctorWithActivePermission()
    {
        var record = Details();

        _repository.Setup(x => x.GetDetailsByIdAsync(1))
            .ReturnsAsync(record);

        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(100))
            .ReturnsAsync(5);

        _repository.Setup(x => x.HasActivePermissionAsync(20, 5))
            .ReturnsAsync(true);

        var result = await _service.GetByIdAsync(1, 100, false);

        Assert.Same(record, result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrow_WhenUserIsNotDoctor()
    {
        _repository.Setup(x => x.GetDetailsByIdAsync(1))
            .ReturnsAsync(Details());

        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(100))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.GetByIdAsync(1, 100, false));
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrow_WhenDoctorHasNoPermission()
    {
        _repository.Setup(x => x.GetDetailsByIdAsync(1))
            .ReturnsAsync(Details());

        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(100))
            .ReturnsAsync(5);

        _repository.Setup(x => x.HasActivePermissionAsync(20, 5))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.GetByIdAsync(1, 100, false));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenUserIsNotDoctor()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(100))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.CreateAsync(ValidRequest(), 100));

        _repository.Verify(
            x => x.AddAsync(It.IsAny<MedicalRecord>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenPatientDoesNotExist()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(100))
            .ReturnsAsync(5);

        _repository.Setup(x => x.PatientExistsAsync(20))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.CreateAsync(ValidRequest(), 100));

        _repository.Verify(
            x => x.AddAsync(It.IsAny<MedicalRecord>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenDoctorHasNoPermission()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(100))
            .ReturnsAsync(5);

        _repository.Setup(x => x.PatientExistsAsync(20))
            .ReturnsAsync(true);

        _repository.Setup(x => x.HasActivePermissionAsync(20, 5))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.CreateAsync(ValidRequest(), 100));

        _repository.Verify(
            x => x.AddAsync(It.IsAny<MedicalRecord>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateRecord_WhenDoctorHasPermission()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(100))
            .ReturnsAsync(5);

        _repository.Setup(x => x.PatientExistsAsync(20))
            .ReturnsAsync(true);

        _repository.Setup(x => x.HasActivePermissionAsync(20, 5))
            .ReturnsAsync(true);

        _repository.Setup(x => x.AddAsync(It.IsAny<MedicalRecord>()))
            .Callback<MedicalRecord>(record => record.Id = 50)
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(ValidRequest(), 100);

        Assert.Equal(50, result);

        _repository.Verify(x => x.AddAsync(
            It.Is<MedicalRecord>(record =>
                record.PatientId == 20 &&
                record.DoctorId == 5 &&
                record.Title == "Consultation" &&
                record.Diagnosis == "Mild hypertension" &&
                record.Description == "Patient consultation" &&
                record.Treatment == "Lifestyle changes" &&
                record.Prescription == "Medication A" &&
                record.RecordDate.Kind == DateTimeKind.Utc)),
            Times.Once);

        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldSaveRecordWithUtcDate()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(100))
            .ReturnsAsync(5);

        _repository.Setup(x => x.PatientExistsAsync(20))
            .ReturnsAsync(true);

        _repository.Setup(x => x.HasActivePermissionAsync(20, 5))
            .ReturnsAsync(true);

        DateTime? recordDate = null;

        _repository.Setup(x => x.AddAsync(It.IsAny<MedicalRecord>()))
            .Callback<MedicalRecord>(record => recordDate = record.RecordDate)
            .Returns(Task.CompletedTask);

        await _service.CreateAsync(ValidRequest(), 100);

        Assert.NotNull(recordDate);
        Assert.Equal(DateTimeKind.Utc, recordDate.Value.Kind);
        Assert.True(recordDate.Value <= DateTime.UtcNow);
        Assert.True(recordDate.Value >= DateTime.UtcNow.AddSeconds(-5));
    }
}
