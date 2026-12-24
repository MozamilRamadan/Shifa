
using Moq;
using Shifa.Application.DTOs.Appointments;
using Shifa.Application.Exceptions;
using Shifa.Application.Interfaces.Appointments;
using Shifa.Application.Services.Appointments;
using Shifa.Domain.Entities.Appointments;
using Shifa.Domain.Enums;

namespace Shifa.UnitTests.Appointments;

public class AppointmentServiceTests
{
    private readonly Mock<IAppointmentRepository> _repository = new();
    private readonly AppointmentService _service;

    public AppointmentServiceTests()
    {
        _service = new AppointmentService(_repository.Object);
    }

    private static CreateAppointmentRequest CreateRequest(
        DateTime? startAt = null,
        DateTime? endAt = null)
    {
        var start = startAt ?? DateTime.UtcNow.AddDays(1);

        return new CreateAppointmentRequest
        {
            DoctorId = 10,
            StartAt = start,
            EndAt = endAt ?? start.AddHours(1),
            Reason = "Consultation"
        };
    }

    private static Appointment CreateAppointment(
        AppointmentStatus status = AppointmentStatus.Pending,
        DateTime? startAt = null,
        DateTime? endAt = null)
    {
        var start = startAt ?? DateTime.UtcNow.AddHours(1);

        return new Appointment
        {
            Id = 1,
            PatientId = 20,
            DoctorId = 10,
            StartAt = start,
            EndAt = endAt ?? start.AddHours(1),
            Reason = "Consultation",
            Status = status
        };
    }

    private void SetupValidBooking()
    {
        _repository
            .Setup(x => x.GetPatientIdByUserIdAsync(5))
            .ReturnsAsync(20);

        _repository
            .Setup(x => x.DoctorExistsAsync(10))
            .ReturnsAsync(true);

        _repository
            .Setup(x => x.IsDoctorAvailableForBookingAsync(10))
            .ReturnsAsync(true);

        _repository
            .Setup(x => x.HasOverlappingAppointmentAsync(
                10,
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>()))
            .ReturnsAsync(false);

        _repository
            .Setup(x => x.AddAsync(It.IsAny<Appointment>()))
            .Callback<Appointment>(a => a.Id = 100)
            .Returns(Task.CompletedTask);

        _repository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);
    }

    // Create appointment

    [Fact]
    public async Task CreateAsync_ShouldCreateAppointment_WhenRequestIsValid()
    {
        SetupValidBooking();

        var request = CreateRequest();

        var result = await _service.CreateAsync(request, 5);

        Assert.Equal(100, result);

        _repository.Verify(
            x => x.AddAsync(It.Is<Appointment>(a =>
                a.PatientId == 20 &&
                a.DoctorId == 10 &&
                a.Status == AppointmentStatus.Pending &&
                a.StartAt == request.StartAt &&
                a.EndAt == request.EndAt)),
            Times.Once);

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowForbidden_WhenUserHasNoPatientProfile()
    {
        _repository
            .Setup(x => x.GetPatientIdByUserIdAsync(5))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<ForbiddenException>(
            () => _service.CreateAsync(CreateRequest(), 5));

        _repository.Verify(
            x => x.DoctorExistsAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldRejectPastAppointment()
    {
        SetupValidBooking();

        var request = CreateRequest(
            DateTime.UtcNow.AddMinutes(-10));

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateAsync(request, 5));

        _repository.Verify(
            x => x.AddAsync(It.IsAny<Appointment>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldRejectEndBeforeStart()
    {
        SetupValidBooking();

        var start = DateTime.UtcNow.AddDays(1);
        var request = CreateRequest(start, start.AddMinutes(-1));

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateAsync(request, 5));
    }

    [Fact]
    public async Task CreateAsync_ShouldRejectEqualStartAndEnd()
    {
        SetupValidBooking();

        var start = DateTime.UtcNow.AddDays(1);
        var request = CreateRequest(start, start);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateAsync(request, 5));
    }

    [Fact]
    public async Task CreateAsync_ShouldRejectNonUtcStartTime()
    {
        SetupValidBooking();

        var start = DateTime.SpecifyKind(
            DateTime.UtcNow.AddDays(1),
            DateTimeKind.Unspecified);

        var request = CreateRequest(start, start.AddHours(1));

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateAsync(request, 5));
    }

    [Fact]
    public async Task CreateAsync_ShouldRejectNonUtcEndTime()
    {
        SetupValidBooking();

        var start = DateTime.UtcNow.AddDays(1);
        var end = DateTime.SpecifyKind(
            start.AddHours(1),
            DateTimeKind.Unspecified);

        var request = CreateRequest(start, end);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateAsync(request, 5));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowNotFound_WhenDoctorDoesNotExist()
    {
        _repository
            .Setup(x => x.GetPatientIdByUserIdAsync(5))
            .ReturnsAsync(20);

        _repository
            .Setup(x => x.DoctorExistsAsync(10))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(CreateRequest(), 5));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowConflict_WhenDoctorIsUnavailable()
    {
        _repository
            .Setup(x => x.GetPatientIdByUserIdAsync(5))
            .ReturnsAsync(20);

        _repository
            .Setup(x => x.DoctorExistsAsync(10))
            .ReturnsAsync(true);

        _repository
            .Setup(x => x.IsDoctorAvailableForBookingAsync(10))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateAsync(CreateRequest(), 5));

        _repository.Verify(
            x => x.HasOverlappingAppointmentAsync(
                It.IsAny<int>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowConflict_WhenAppointmentOverlaps()
    {
        SetupValidBooking();

        _repository
            .Setup(x => x.HasOverlappingAppointmentAsync(
                10,
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateAsync(CreateRequest(), 5));

        _repository.Verify(
            x => x.AddAsync(It.IsAny<Appointment>()),
            Times.Never);
    }

    // Patient appointments

    [Fact]
    public async Task GetMyPatientAppointmentsAsync_ShouldReturnAppointments()
    {
        var expected = new PagedAppointmentsResponse
        {
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 1
        };

        _repository
            .Setup(x => x.GetPatientIdByUserIdAsync(5))
            .ReturnsAsync(20);

        _repository
            .Setup(x => x.GetPatientAppointmentsAsync(20, 1, 10))
            .ReturnsAsync(expected);

        var result = await _service.GetMyPatientAppointmentsAsync(5, 1, 10);

        Assert.Same(expected, result);
    }

    [Fact]
    public async Task GetMyPatientAppointmentsAsync_ShouldThrowNotFound_WhenProfileMissing()
    {
        _repository
            .Setup(x => x.GetPatientIdByUserIdAsync(5))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetMyPatientAppointmentsAsync(5, 1, 10));
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    public async Task GetMyPatientAppointmentsAsync_ShouldRejectInvalidPagination(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetMyPatientAppointmentsAsync(
                5, pageNumber, pageSize));

        _repository.Verify(
            x => x.GetPatientIdByUserIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    // Doctor appointments

    [Fact]
    public async Task GetMyDoctorAppointmentsAsync_ShouldReturnAppointments()
    {
        var expected = new PagedAppointmentsResponse
        {
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 2
        };

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync(10);

        _repository
            .Setup(x => x.GetDoctorAppointmentsAsync(10, 1, 10))
            .ReturnsAsync(expected);

        var result = await _service.GetMyDoctorAppointmentsAsync(7, 1, 10);

        Assert.Same(expected, result);
    }

    [Fact]
    public async Task GetMyDoctorAppointmentsAsync_ShouldThrowNotFound_WhenProfileMissing()
    {
        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetMyDoctorAppointmentsAsync(7, 1, 10));
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task GetMyDoctorAppointmentsAsync_ShouldRejectInvalidPagination(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetMyDoctorAppointmentsAsync(
                7, pageNumber, pageSize));

        _repository.Verify(
            x => x.GetDoctorIdByUserIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    // Update appointment status

    [Fact]
    public async Task UpdateStatusAsync_ShouldThrowNotFound_WhenAppointmentDoesNotExist()
    {
        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Appointment?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateStatusAsync(
                1,
                new UpdateAppointmentStatusRequest { Status = "Confirmed" },
                7));
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldThrowForbidden_WhenDoctorProfileMissing()
    {
        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(CreateAppointment());

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<ForbiddenException>(
            () => _service.UpdateStatusAsync(
                1,
                new UpdateAppointmentStatusRequest { Status = "Confirmed" },
                7));
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldThrowForbidden_WhenAppointmentBelongsToAnotherDoctor()
    {
        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(CreateAppointment());

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync(99);

        await Assert.ThrowsAsync<ForbiddenException>(
            () => _service.UpdateStatusAsync(
                1,
                new UpdateAppointmentStatusRequest { Status = "Confirmed" },
                7));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Invalid")]
    [InlineData("999")]
    public async Task UpdateStatusAsync_ShouldRejectInvalidStatus(string status)
    {
        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(CreateAppointment());

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync(10);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateStatusAsync(
                1,
                new UpdateAppointmentStatusRequest { Status = status },
                7));
    }

    [Theory]
    [InlineData(AppointmentStatus.Cancelled)]
    [InlineData(AppointmentStatus.Completed)]
    [InlineData(AppointmentStatus.NoShow)]
    public async Task UpdateStatusAsync_ShouldRejectTerminalAppointment(
        AppointmentStatus status)
    {
        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(CreateAppointment(status));

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync(10);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.UpdateStatusAsync(
                1,
                new UpdateAppointmentStatusRequest { Status = "Confirmed" },
                7));
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldRejectPendingToCompleted()
    {
        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(CreateAppointment());

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync(10);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.UpdateStatusAsync(
                1,
                new UpdateAppointmentStatusRequest { Status = "Completed" },
                7));
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldRejectExpiredAppointmentConfirmation()
    {
        var appointment = CreateAppointment(
            AppointmentStatus.Pending,
            DateTime.UtcNow.AddHours(-3),
            DateTime.UtcNow.AddHours(-2));

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(appointment);

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync(10);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.UpdateStatusAsync(
                1,
                new UpdateAppointmentStatusRequest { Status = "Confirmed" },
                7));
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldRejectCompletionBeforeAppointmentEnd()
    {
        var appointment = CreateAppointment(
            AppointmentStatus.Confirmed,
            DateTime.UtcNow.AddMinutes(-10),
            DateTime.UtcNow.AddHours(1));

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(appointment);

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync(10);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.UpdateStatusAsync(
                1,
                new UpdateAppointmentStatusRequest { Status = "Completed" },
                7));
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldRejectNoShowBeforeAppointmentEnd()
    {
        var appointment = CreateAppointment(
            AppointmentStatus.Confirmed,
            DateTime.UtcNow.AddMinutes(-10),
            DateTime.UtcNow.AddHours(1));

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(appointment);

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync(10);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.UpdateStatusAsync(
                1,
                new UpdateAppointmentStatusRequest { Status = "NoShow" },
                7));
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldConfirmPendingAppointment()
    {
        var appointment = CreateAppointment();

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(appointment);

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync(10);

        _repository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _service.UpdateStatusAsync(
            1,
            new UpdateAppointmentStatusRequest
            {
                Status = "Confirmed",
                Notes = "Confirmed by doctor"
            },
            7);

        Assert.Equal("Confirmed", result.Status);
        Assert.Equal("Confirmed by doctor", result.Notes);
        Assert.Equal(AppointmentStatus.Confirmed, appointment.Status);

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldCompleteConfirmedAppointmentAfterEnd()
    {
        var appointment = CreateAppointment(
            AppointmentStatus.Confirmed,
            DateTime.UtcNow.AddHours(-3),
            DateTime.UtcNow.AddHours(-2));

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(appointment);

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync(10);

        _repository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _service.UpdateStatusAsync(
            1,
            new UpdateAppointmentStatusRequest { Status = "Completed" },
            7);

        Assert.Equal("Completed", result.Status);
        Assert.Equal(AppointmentStatus.Completed, appointment.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldMarkNoShowAfterEnd()
    {
        var appointment = CreateAppointment(
            AppointmentStatus.Confirmed,
            DateTime.UtcNow.AddHours(-3),
            DateTime.UtcNow.AddHours(-2));

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(appointment);

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync(10);

        _repository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _service.UpdateStatusAsync(
            1,
            new UpdateAppointmentStatusRequest { Status = "NoShow" },
            7);

        Assert.Equal("NoShow", result.Status);
        Assert.Equal(AppointmentStatus.NoShow, appointment.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldPreserveNotes_WhenRequestNotesAreNull()
    {
        var appointment = CreateAppointment();
        appointment.Notes = "Existing notes";

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(appointment);

        _repository
            .Setup(x => x.GetDoctorIdByUserIdAsync(7))
            .ReturnsAsync(10);

        _repository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _service.UpdateStatusAsync(
            1,
            new UpdateAppointmentStatusRequest { Status = "Confirmed" },
            7);

        Assert.Equal("Existing notes", result.Notes);
    }
}
