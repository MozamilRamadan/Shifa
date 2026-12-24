
using Moq;
using Shifa.Application.DTOs.Permissions;
using Shifa.Application.Exceptions;
using Shifa.Application.Interfaces.Permissions;
using Shifa.Application.Services.Permissions;
using Shifa.Domain.Entities.Permissions;
using Shifa.Domain.Enums;

namespace Shifa.UnitTests.Permissions;

public class PermissionServiceTests
{
    private readonly Mock<IPermissionRepository> _repository = new();
    private readonly PermissionService _service;

    public PermissionServiceTests()
    {
        _service = new PermissionService(_repository.Object);
    }

    [Fact]
    public async Task CreateRequestAsync_ShouldCreatePendingRequest()
    {
        PermissionRequest? addedRequest = null;

        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(10))
            .ReturnsAsync(5);
        _repository.Setup(x => x.PatientExistsAsync(20))
            .ReturnsAsync(true);
        _repository.Setup(x => x.PendingRequestExistsAsync(20, 5))
            .ReturnsAsync(false);
        _repository.Setup(x => x.AddAsync(It.IsAny<PermissionRequest>()))
            .Callback<PermissionRequest>(request =>
            {
                request.Id = 100;
                addedRequest = request;
            })
            .Returns(Task.CompletedTask);

        var result = await _service.CreateRequestAsync(20, "Treatment", 10);

        Assert.Equal(100, result);
        Assert.NotNull(addedRequest);
        Assert.Equal(20, addedRequest.PatientId);
        Assert.Equal(5, addedRequest.DoctorId);
        Assert.Equal("Treatment", addedRequest.Reason);
        Assert.Equal(PermissionStatus.Pending, addedRequest.Status);

        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateRequestAsync_ShouldAllowNullReason()
    {
        PermissionRequest? addedRequest = null;

        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(10))
            .ReturnsAsync(5);
        _repository.Setup(x => x.PatientExistsAsync(20))
            .ReturnsAsync(true);
        _repository.Setup(x => x.PendingRequestExistsAsync(20, 5))
            .ReturnsAsync(false);
        _repository.Setup(x => x.AddAsync(It.IsAny<PermissionRequest>()))
            .Callback<PermissionRequest>(request => addedRequest = request)
            .Returns(Task.CompletedTask);

        await _service.CreateRequestAsync(20, null, 10);

        Assert.NotNull(addedRequest);
        Assert.Null(addedRequest.Reason);
    }

    [Fact]
    public async Task CreateRequestAsync_ShouldThrowForbidden_WhenDoctorProfileDoesNotExist()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(10))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<ForbiddenException>(
            () => _service.CreateRequestAsync(20, null, 10));

        _repository.Verify(x => x.PatientExistsAsync(It.IsAny<int>()), Times.Never);
        _repository.Verify(x => x.AddAsync(It.IsAny<PermissionRequest>()), Times.Never);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateRequestAsync_ShouldThrowNotFound_WhenPatientDoesNotExist()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(10))
            .ReturnsAsync(5);
        _repository.Setup(x => x.PatientExistsAsync(20))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateRequestAsync(20, null, 10));

        _repository.Verify(x => x.AddAsync(It.IsAny<PermissionRequest>()), Times.Never);
    }

    [Fact]
    public async Task CreateRequestAsync_ShouldThrowConflict_WhenPendingRequestAlreadyExists()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(10))
            .ReturnsAsync(5);
        _repository.Setup(x => x.PatientExistsAsync(20))
            .ReturnsAsync(true);
        _repository.Setup(x => x.PendingRequestExistsAsync(20, 5))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateRequestAsync(20, null, 10));

        _repository.Verify(x => x.AddAsync(It.IsAny<PermissionRequest>()), Times.Never);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task GetMyRequestsAsync_ShouldReturnPatientRequests()
    {
        var response = new PagedPermissionsResponse<PermissionRequestResponse>
        {
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 1,
            TotalPages = 1,
            Data = [new PermissionRequestResponse { Id = 1 }]
        };

        _repository.Setup(x => x.GetPatientIdByUserIdAsync(10))
            .ReturnsAsync(20);
        _repository.Setup(x => x.GetPatientRequestsAsync(20, 1, 10))
            .ReturnsAsync(response);

        var result = await _service.GetMyRequestsAsync(10, 1, 10);

        Assert.Same(response, result);
    }

    [Fact]
    public async Task GetMyRequestsAsync_ShouldThrowNotFound_WhenPatientProfileDoesNotExist()
    {
        _repository.Setup(x => x.GetPatientIdByUserIdAsync(10))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetMyRequestsAsync(10, 1, 10));

        _repository.Verify(
            x => x.GetPatientRequestsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    public async Task GetMyRequestsAsync_ShouldThrowArgumentException_WhenPaginationIsInvalid(
        int pageNumber, int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetMyRequestsAsync(10, pageNumber, pageSize));

        _repository.Verify(
            x => x.GetPatientIdByUserIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task RespondToRequestAsync_ShouldApprovePendingRequest()
    {
        var request = new PermissionRequest
        {
            Id = 7,
            PatientId = 20,
            DoctorId = 5,
            Status = PermissionStatus.Pending
        };

        _repository.Setup(x => x.GetPatientIdByUserIdAsync(10))
            .ReturnsAsync(20);
        _repository.Setup(x => x.GetRequestEntityByIdAsync(7, 20))
            .ReturnsAsync(request);

        var result = await _service.RespondToRequestAsync(7, true, 10);

        Assert.Equal(7, result.Id);
        Assert.Equal("Approved", result.Status);
        Assert.NotNull(result.RespondedAt);
        Assert.Equal(PermissionStatus.Approved, request.Status);

        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task RespondToRequestAsync_ShouldRejectPendingRequest()
    {
        var request = new PermissionRequest
        {
            Id = 7,
            PatientId = 20,
            DoctorId = 5,
            Status = PermissionStatus.Pending
        };

        _repository.Setup(x => x.GetPatientIdByUserIdAsync(10))
            .ReturnsAsync(20);
        _repository.Setup(x => x.GetRequestEntityByIdAsync(7, 20))
            .ReturnsAsync(request);

        var result = await _service.RespondToRequestAsync(7, false, 10);

        Assert.Equal("Rejected", result.Status);
        Assert.Equal(PermissionStatus.Rejected, request.Status);
        Assert.NotNull(result.RespondedAt);
    }

    [Fact]
    public async Task RespondToRequestAsync_ShouldThrowNotFound_WhenPatientProfileDoesNotExist()
    {
        _repository.Setup(x => x.GetPatientIdByUserIdAsync(10))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.RespondToRequestAsync(7, true, 10));

        _repository.Verify(
            x => x.GetRequestEntityByIdAsync(It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task RespondToRequestAsync_ShouldThrowNotFound_WhenRequestDoesNotExist()
    {
        _repository.Setup(x => x.GetPatientIdByUserIdAsync(10))
            .ReturnsAsync(20);
        _repository.Setup(x => x.GetRequestEntityByIdAsync(7, 20))
            .ReturnsAsync((PermissionRequest?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.RespondToRequestAsync(7, true, 10));
    }

    [Theory]
    [InlineData(PermissionStatus.Approved)]
    [InlineData(PermissionStatus.Rejected)]
    [InlineData(PermissionStatus.Revoked)]
    [InlineData(PermissionStatus.Expired)]
    public async Task RespondToRequestAsync_ShouldThrowConflict_WhenRequestIsNotPending(
        PermissionStatus status)
    {
        var request = new PermissionRequest
        {
            Id = 7,
            PatientId = 20,
            Status = status
        };

        _repository.Setup(x => x.GetPatientIdByUserIdAsync(10))
            .ReturnsAsync(20);
        _repository.Setup(x => x.GetRequestEntityByIdAsync(7, 20))
            .ReturnsAsync(request);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.RespondToRequestAsync(7, true, 10));

        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task RevokePermissionAsync_ShouldRevokeApprovedPermission()
    {
        var request = new PermissionRequest
        {
            Id = 7,
            PatientId = 20,
            Status = PermissionStatus.Approved
        };

        _repository.Setup(x => x.GetPatientIdByUserIdAsync(10))
            .ReturnsAsync(20);
        _repository.Setup(x => x.GetRequestEntityByIdAsync(7, 20))
            .ReturnsAsync(request);

        var result = await _service.RevokePermissionAsync(7, 10);

        Assert.Equal("Revoked", result.Status);
        Assert.Equal(PermissionStatus.Revoked, request.Status);
        Assert.NotNull(result.RespondedAt);

        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task RevokePermissionAsync_ShouldThrowNotFound_WhenPatientProfileDoesNotExist()
    {
        _repository.Setup(x => x.GetPatientIdByUserIdAsync(10))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.RevokePermissionAsync(7, 10));

        _repository.Verify(
            x => x.GetRequestEntityByIdAsync(It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task RevokePermissionAsync_ShouldThrowNotFound_WhenRequestDoesNotExist()
    {
        _repository.Setup(x => x.GetPatientIdByUserIdAsync(10))
            .ReturnsAsync(20);
        _repository.Setup(x => x.GetRequestEntityByIdAsync(7, 20))
            .ReturnsAsync((PermissionRequest?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.RevokePermissionAsync(7, 10));
    }

    [Theory]
    [InlineData(PermissionStatus.Pending)]
    [InlineData(PermissionStatus.Rejected)]
    [InlineData(PermissionStatus.Revoked)]
    [InlineData(PermissionStatus.Expired)]
    public async Task RevokePermissionAsync_ShouldThrowConflict_WhenPermissionIsNotApproved(
        PermissionStatus status)
    {
        var request = new PermissionRequest
        {
            Id = 7,
            PatientId = 20,
            Status = status
        };

        _repository.Setup(x => x.GetPatientIdByUserIdAsync(10))
            .ReturnsAsync(20);
        _repository.Setup(x => x.GetRequestEntityByIdAsync(7, 20))
            .ReturnsAsync(request);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.RevokePermissionAsync(7, 10));

        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task GetMyApprovedPatientsAsync_ShouldReturnApprovedPatients()
    {
        var response = new PagedPermissionsResponse<ApprovedPatientResponse>
        {
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 1,
            TotalPages = 1,
            Data = [new ApprovedPatientResponse { PatientId = 20 }]
        };

        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(10))
            .ReturnsAsync(5);
        _repository.Setup(x => x.GetApprovedPatientsAsync(5, 1, 10))
            .ReturnsAsync(response);

        var result = await _service.GetMyApprovedPatientsAsync(10, 1, 10);

        Assert.Same(response, result);
    }

    [Fact]
    public async Task GetMyApprovedPatientsAsync_ShouldThrowForbidden_WhenDoctorProfileDoesNotExist()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(10))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<ForbiddenException>(
            () => _service.GetMyApprovedPatientsAsync(10, 1, 10));

        _repository.Verify(
            x => x.GetApprovedPatientsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task GetMyApprovedPatientsAsync_ShouldThrowArgumentException_WhenPaginationIsInvalid(
        int pageNumber, int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetMyApprovedPatientsAsync(10, pageNumber, pageSize));

        _repository.Verify(
            x => x.GetDoctorIdByUserIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetMySentRequestsAsync_ShouldReturnDoctorRequests()
    {
        var response = new PagedPermissionsResponse<PermissionRequestResponse>
        {
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 1,
            TotalPages = 1,
            Data = [new PermissionRequestResponse { Id = 7 }]
        };

        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(10))
            .ReturnsAsync(5);
        _repository.Setup(x => x.GetDoctorRequestsAsync(5, 1, 10))
            .ReturnsAsync(response);

        var result = await _service.GetMySentRequestsAsync(10, 1, 10);

        Assert.Same(response, result);
    }

    [Fact]
    public async Task GetMySentRequestsAsync_ShouldThrowForbidden_WhenDoctorProfileDoesNotExist()
    {
        _repository.Setup(x => x.GetDoctorIdByUserIdAsync(10))
            .ReturnsAsync((int?)null);

        await Assert.ThrowsAsync<ForbiddenException>(
            () => _service.GetMySentRequestsAsync(10, 1, 10));

        _repository.Verify(
            x => x.GetDoctorRequestsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task GetMySentRequestsAsync_ShouldThrowArgumentException_WhenPaginationIsInvalid(
        int pageNumber, int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetMySentRequestsAsync(10, pageNumber, pageSize));

        _repository.Verify(
            x => x.GetDoctorIdByUserIdAsync(It.IsAny<int>()),
            Times.Never);
    }
}
