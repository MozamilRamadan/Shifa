
using Moq;
using Shifa.Application.DTOs.Admin;
using Shifa.Application.Exceptions;
using Shifa.Application.Interfaces.Admin;
using Shifa.Application.Services.Admin;
using Shifa.Domain.Entities.Administration;
using Shifa.Domain.Enums;

namespace Shifa.UnitTests.Admin;

public class AdminServiceTests
{
    private readonly Mock<IAdminRepository> _repository = new();
    private readonly Mock<IAuditLogService> _auditLog = new();
    private readonly AdminService _service;

    public AdminServiceTests()
    {
        _service = new AdminService(
            _repository.Object,
            _auditLog.Object);
    }

    private static PagedAdminResponse<T> CreatePagedResponse<T>(
        int pageNumber = 1,
        int pageSize = 10,
        int totalCount = 0)
    {
        return new PagedAdminResponse<T>
        {
            Items = Array.Empty<T>(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    // Dashboard

    [Fact]
    public async Task GetDashboardAsync_ShouldReturnDashboard()
    {
        var dashboard = new AdminDashboardResponse
        {
            TotalUsers = 100,
            TotalPatients = 70,
            TotalDoctors = 30,
            VerifiedDoctors = 20,
            PendingDoctors = 10,
            TotalAppointments = 50,
            PendingAppointments = 5,
            TotalMedicalRecords = 200
        };

        _repository.Setup(x => x.GetDashboardAsync())
            .ReturnsAsync(dashboard);

        var result = await _service.GetDashboardAsync();

        Assert.Same(dashboard, result);

        _repository.Verify(
            x => x.GetDashboardAsync(),
            Times.Once);
    }

    // Users

    [Fact]
    public async Task GetUsersAsync_ShouldReturnUsers()
    {
        var response = CreatePagedResponse<AdminUserResponse>(1, 10, 20);

        _repository.Setup(x => x.GetUsersAsync(1, 10))
            .ReturnsAsync(response);

        var result = await _service.GetUsersAsync(1, 10);

        Assert.Same(response, result);
    }

    // Doctors

    [Fact]
    public async Task GetDoctorsAsync_ShouldReturnDoctors()
    {
        var response = CreatePagedResponse<AdminDoctorResponse>(1, 10, 5);

        _repository.Setup(x => x.GetDoctorsAsync(1, 10))
            .ReturnsAsync(response);

        var result = await _service.GetDoctorsAsync(1, 10);

        Assert.Same(response, result);
    }

    // Patients

    [Fact]
    public async Task GetPatientsAsync_ShouldReturnPatients()
    {
        var response = CreatePagedResponse<AdminPatientResponse>(1, 10, 15);

        _repository.Setup(x => x.GetPatientsAsync(1, 10))
            .ReturnsAsync(response);

        var result = await _service.GetPatientsAsync(1, 10);

        Assert.Same(response, result);
    }

    // Permissions

    [Fact]
    public async Task GetPermissionsAsync_ShouldReturnPermissions()
    {
        var response = CreatePagedResponse<AdminPermissionResponse>(1, 10, 8);

        _repository.Setup(x => x.GetPermissionsAsync(1, 10))
            .ReturnsAsync(response);

        var result = await _service.GetPermissionsAsync(1, 10);

        Assert.Same(response, result);
    }

    // Appointments

    [Fact]
    public async Task GetAppointmentsAsync_ShouldReturnAppointments()
    {
        var response = CreatePagedResponse<AdminAppointmentResponse>(1, 10, 12);

        _repository.Setup(x => x.GetAppointmentsAsync(1, 10))
            .ReturnsAsync(response);

        var result = await _service.GetAppointmentsAsync(1, 10);

        Assert.Same(response, result);
    }

    // Medical Records

    [Fact]
    public async Task GetMedicalRecordsAsync_ShouldReturnMedicalRecords()
    {
        var response = CreatePagedResponse<AdminMedicalRecordResponse>(
            1, 10, 25);

        _repository.Setup(x => x.GetMedicalRecordsAsync(1, 10))
            .ReturnsAsync(response);

        var result = await _service.GetMedicalRecordsAsync(1, 10);

        Assert.Same(response, result);
    }

    // Pagination validation

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    public async Task GetUsersAsync_ShouldThrowArgumentException_WhenPaginationIsInvalid(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetUsersAsync(pageNumber, pageSize));

        _repository.Verify(
            x => x.GetUsersAsync(
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 101)]
    public async Task GetDoctorsAsync_ShouldThrowArgumentException_WhenPaginationIsInvalid(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetDoctorsAsync(pageNumber, pageSize));

        _repository.Verify(
            x => x.GetDoctorsAsync(
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 101)]
    public async Task GetPatientsAsync_ShouldThrowArgumentException_WhenPaginationIsInvalid(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetPatientsAsync(pageNumber, pageSize));

        _repository.Verify(
            x => x.GetPatientsAsync(
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 101)]
    public async Task GetPermissionsAsync_ShouldThrowArgumentException_WhenPaginationIsInvalid(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetPermissionsAsync(pageNumber, pageSize));

        _repository.Verify(
            x => x.GetPermissionsAsync(
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 101)]
    public async Task GetAppointmentsAsync_ShouldThrowArgumentException_WhenPaginationIsInvalid(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetAppointmentsAsync(pageNumber, pageSize));

        _repository.Verify(
            x => x.GetAppointmentsAsync(
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 101)]
    public async Task GetMedicalRecordsAsync_ShouldThrowArgumentException_WhenPaginationIsInvalid(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetMedicalRecordsAsync(pageNumber, pageSize));

        _repository.Verify(
            x => x.GetMedicalRecordsAsync(
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    // Audit Logs

    [Fact]
    public async Task GetAuditLogsAsync_ShouldMapAuditLogsToResponses()
    {
        var timestamp = DateTime.UtcNow;

        IReadOnlyList<AuditLog> logs = new List<AuditLog>
        {
            new()
            {
                Id = 10,
                UserId = 5,
                Action = "UserStatusUpdated",
                EntityName = "User",
                EntityId = "20",
                Details = "User disabled.",
                IpAddress = "127.0.0.1",
                Timestamp = timestamp
            }
        };

        _auditLog.Setup(x => x.GetPagedAsync(
                1, 10, "UserStatusUpdated", "User", 5))
            .ReturnsAsync((logs, 1));

        var result = await _service.GetAuditLogsAsync(
            1, 10, "UserStatusUpdated", "User", 5);

        Assert.Single(result.Items);
        Assert.Equal(1, result.TotalCount);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);

        var item = result.Items[0];

        Assert.Equal(10, item.Id);
        Assert.Equal(5, item.UserId);
        Assert.Equal("UserStatusUpdated", item.Action);
        Assert.Equal("User", item.EntityName);
        Assert.Equal("20", item.EntityId);
        Assert.Equal("User disabled.", item.Details);
        Assert.Equal("127.0.0.1", item.IpAddress);
        Assert.Equal(timestamp, item.Timestamp);
    }

    [Fact]
    public async Task GetAuditLogsAsync_ShouldPassFiltersToAuditLogService()
    {
        _auditLog.Setup(x => x.GetPagedAsync(
                2, 20, null, null, null))
            .ReturnsAsync((
                (IReadOnlyList<AuditLog>)Array.Empty<AuditLog>(),
                0));

        await _service.GetAuditLogsAsync(2, 20, null, null, null);

        _auditLog.Verify(
            x => x.GetPagedAsync(2, 20, null, null, null),
            Times.Once);
    }

    [Fact]
    public async Task GetAuditLogsAsync_ShouldThrowArgumentException_WhenUserIdIsInvalid()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetAuditLogsAsync(
                1, 10, null, null, 0));

        _auditLog.Verify(
            x => x.GetPagedAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<int?>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 101)]
    public async Task GetAuditLogsAsync_ShouldThrowArgumentException_WhenPaginationIsInvalid(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetAuditLogsAsync(
                pageNumber, pageSize, null, null, null));

        _auditLog.Verify(
            x => x.GetPagedAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<int?>()),
            Times.Never);
    }

    // Update User Status

    [Fact]
    public async Task UpdateUserStatusAsync_ShouldUpdateUserAndWriteAuditLog()
    {
        var request = new UpdateUserStatusRequest
        {
            IsActive = false
        };

        _repository.Setup(x => x.UpdateUserStatusAsync(10, false))
            .ReturnsAsync(true);

        await _service.UpdateUserStatusAsync(
            10, request, 5, "127.0.0.1");

        _repository.Verify(
            x => x.UpdateUserStatusAsync(10, false),
            Times.Once);

        _auditLog.Verify(
            x => x.LogAsync(It.Is<AuditLog>(log =>
                log.UserId == 5 &&
                log.Action == "UserStatusUpdated" &&
                log.EntityName == "User" &&
                log.EntityId == "10" &&
                log.Details == "IsActive changed to False." &&
                log.IpAddress == "127.0.0.1" &&
                log.Timestamp != default)),
            Times.Once);
    }

    [Fact]
    public async Task UpdateUserStatusAsync_ShouldThrowNotFound_WhenUserDoesNotExist()
    {
        _repository.Setup(x => x.UpdateUserStatusAsync(10, false))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateUserStatusAsync(
                10,
                new UpdateUserStatusRequest { IsActive = false },
                5,
                null));

        _auditLog.Verify(
            x => x.LogAsync(It.IsAny<AuditLog>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-1, 5)]
    [InlineData(10, 0)]
    [InlineData(10, -1)]
    public async Task UpdateUserStatusAsync_ShouldThrowArgumentException_WhenIdsAreInvalid(
        int userId,
        int adminUserId)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateUserStatusAsync(
                userId,
                new UpdateUserStatusRequest(),
                adminUserId,
                null));

        _repository.Verify(
            x => x.UpdateUserStatusAsync(
                It.IsAny<int>(),
                It.IsAny<bool>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateUserStatusAsync_ShouldThrowArgumentNullException_WhenRequestIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.UpdateUserStatusAsync(
                10, null!, 5, null));

        _repository.Verify(
            x => x.UpdateUserStatusAsync(
                It.IsAny<int>(),
                It.IsAny<bool>()),
            Times.Never);
    }

    // Update Doctor Application Status

    [Theory]
    [InlineData(DoctorApplicationStatus.Approved)]
    [InlineData(DoctorApplicationStatus.Rejected)]
    public async Task UpdateDoctorApplicationStatusAsync_ShouldUpdateDoctorAndWriteAuditLog(
        DoctorApplicationStatus status)
    {
        var request = new UpdateDoctorVerificationRequest
        {
            ApplicationStatus = status
        };

        _repository.Setup(x => x.UpdateDoctorApplicationStatusAsync(7, status))
            .ReturnsAsync(true);

        await _service.UpdateDoctorApplicationStatusAsync(
            7, request, 5, "127.0.0.1");

        _repository.Verify(
            x => x.UpdateDoctorApplicationStatusAsync(7, status),
            Times.Once);

        _auditLog.Verify(
            x => x.LogAsync(It.Is<AuditLog>(log =>
                log.UserId == 5 &&
                log.Action == "DoctorApplicationStatusUpdated" &&
                log.EntityName == "Doctor" &&
                log.EntityId == "7" &&
                log.Details == $"ApplicationStatus changed to {status}." &&
                log.IpAddress == "127.0.0.1" &&
                log.Timestamp != default)),
            Times.Once);
    }

    [Fact]
    public async Task UpdateDoctorApplicationStatusAsync_ShouldThrowNotFound_WhenDoctorDoesNotExist()
    {
        _repository.Setup(x => x.UpdateDoctorApplicationStatusAsync(
                7, DoctorApplicationStatus.Approved))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateDoctorApplicationStatusAsync(
                7,
                new UpdateDoctorVerificationRequest
                {
                    ApplicationStatus = DoctorApplicationStatus.Approved
                },
                5,
                null));

        _auditLog.Verify(
            x => x.LogAsync(It.IsAny<AuditLog>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateDoctorApplicationStatusAsync_ShouldRejectPendingStatus()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateDoctorApplicationStatusAsync(
                7,
                new UpdateDoctorVerificationRequest
                {
                    ApplicationStatus = DoctorApplicationStatus.Pending
                },
                5,
                null));

        _repository.Verify(
            x => x.UpdateDoctorApplicationStatusAsync(
                It.IsAny<int>(),
                It.IsAny<DoctorApplicationStatus>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateDoctorApplicationStatusAsync_ShouldRejectUndefinedStatus()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateDoctorApplicationStatusAsync(
                7,
                new UpdateDoctorVerificationRequest
                {
                    ApplicationStatus = (DoctorApplicationStatus)99
                },
                5,
                null));

        _repository.Verify(
            x => x.UpdateDoctorApplicationStatusAsync(
                It.IsAny<int>(),
                It.IsAny<DoctorApplicationStatus>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-1, 5)]
    [InlineData(7, 0)]
    [InlineData(7, -1)]
    public async Task UpdateDoctorApplicationStatusAsync_ShouldThrowArgumentException_WhenIdsAreInvalid(
        int doctorId,
        int adminUserId)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateDoctorApplicationStatusAsync(
                doctorId,
                new UpdateDoctorVerificationRequest
                {
                    ApplicationStatus = DoctorApplicationStatus.Approved
                },
                adminUserId,
                null));

        _repository.Verify(
            x => x.UpdateDoctorApplicationStatusAsync(
                It.IsAny<int>(),
                It.IsAny<DoctorApplicationStatus>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateDoctorApplicationStatusAsync_ShouldThrowArgumentNullException_WhenRequestIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.UpdateDoctorApplicationStatusAsync(
                7, null!, 5, null));

        _repository.Verify(
            x => x.UpdateDoctorApplicationStatusAsync(
                It.IsAny<int>(),
                It.IsAny<DoctorApplicationStatus>()),
            Times.Never);
    }
}
