
using Moq;
using Shifa.Application.DTOs.Doctors;
using Shifa.Application.Exceptions;
using Shifa.Application.Interfaces.Doctors;
using Shifa.Application.Services.Doctors;
using Shifa.Domain.Enums;

namespace Shifa.UnitTests.Doctors;

public class DoctorServiceTests
{
    private readonly Mock<IDoctorRepository> _repository = new();
    private readonly DoctorService _service;

    public DoctorServiceTests()
    {
        _service = new DoctorService(_repository.Object);
    }

    private static DoctorProfileResponse CreateProfile(
        int userId = 1,
        string licenseNumber = "DOC-10001")
    {
        return new DoctorProfileResponse
        {
            DoctorId = 1,
            UserId = userId,
            Specialization = "Cardiology",
            LicenseNumber = licenseNumber,
            Qualification = "M.B.B.Ch",
            YearsOfExperience = 5,
            ClinicAddress = "Cairo",
            ApplicationStatus = DoctorApplicationStatus.Pending
        };
    }

    private static CreateDoctorProfileRequest CreateRequest(
        string licenseNumber = "DOC-10001")
    {
        return new CreateDoctorProfileRequest
        {
            Specialization = "Cardiology",
            LicenseNumber = licenseNumber,
            Qualification = "M.B.B.Ch",
            YearsOfExperience = 5,
            ClinicAddress = "Cairo"
        };
    }

    private static UpdateDoctorProfileRequest CreateUpdateRequest(
        string licenseNumber = "DOC-10001")
    {
        return new UpdateDoctorProfileRequest
        {
            Specialization = "Cardiology",
            LicenseNumber = licenseNumber,
            Qualification = "M.B.B.Ch",
            YearsOfExperience = 5,
            ClinicAddress = "Cairo"
        };
    }

    [Fact]
    public async Task GetMyProfileAsync_ShouldReturnProfile_WhenProfileExists()
    {
        var profile = CreateProfile();

        _repository
            .Setup(x => x.GetByUserIdAsync(1))
            .ReturnsAsync(profile);

        var result = await _service.GetMyProfileAsync(1);

        Assert.NotNull(result);
        Assert.Same(profile, result);
    }

    [Fact]
    public async Task GetMyProfileAsync_ShouldReturnNull_WhenProfileDoesNotExist()
    {
        _repository
            .Setup(x => x.GetByUserIdAsync(1))
            .ReturnsAsync((DoctorProfileResponse?)null);

        var result = await _service.GetMyProfileAsync(1);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateProfileAsync_ShouldCreateProfile_WhenDataIsValid()
    {
        var request = CreateRequest();
        var profile = CreateProfile();

        _repository
            .Setup(x => x.GetByUserIdAsync(1))
            .ReturnsAsync((DoctorProfileResponse?)null);

        _repository
            .Setup(x => x.LicenseNumberExistsAsync(request.LicenseNumber))
            .ReturnsAsync(false);

        _repository
            .Setup(x => x.CreateAsync(1, request))
            .ReturnsAsync(profile);

        var result = await _service.CreateProfileAsync(1, request);

        Assert.Same(profile, result);

        _repository.Verify(
            x => x.CreateAsync(1, request),
            Times.Once);
    }

    [Fact]
    public async Task CreateProfileAsync_ShouldThrowConflict_WhenProfileAlreadyExists()
    {
        _repository
            .Setup(x => x.GetByUserIdAsync(1))
            .ReturnsAsync(CreateProfile());

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateProfileAsync(1, CreateRequest()));

        _repository.Verify(
            x => x.LicenseNumberExistsAsync(It.IsAny<string>()),
            Times.Never);

        _repository.Verify(
            x => x.CreateAsync(
                It.IsAny<int>(),
                It.IsAny<CreateDoctorProfileRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateProfileAsync_ShouldThrowConflict_WhenLicenseNumberAlreadyExists()
    {
        var request = CreateRequest();

        _repository
            .Setup(x => x.GetByUserIdAsync(1))
            .ReturnsAsync((DoctorProfileResponse?)null);

        _repository
            .Setup(x => x.LicenseNumberExistsAsync(request.LicenseNumber))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateProfileAsync(1, request));

        _repository.Verify(
            x => x.CreateAsync(
                It.IsAny<int>(),
                It.IsAny<CreateDoctorProfileRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateProfileAsync_ShouldThrowInvalidOperation_WhenRepositoryReturnsNull()
    {
        var request = CreateRequest();

        _repository
            .Setup(x => x.GetByUserIdAsync(1))
            .ReturnsAsync((DoctorProfileResponse?)null);

        _repository
            .Setup(x => x.LicenseNumberExistsAsync(request.LicenseNumber))
            .ReturnsAsync(false);

        _repository
            .Setup(x => x.CreateAsync(1, request))
            .ReturnsAsync((DoctorProfileResponse?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateProfileAsync(1, request));
    }

    [Fact]
    public async Task SearchAsync_ShouldReturnResults_WhenParametersAreValid()
    {
        var expected = new PagedDoctorsResponse
        {
            Items = [],
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 0
        };

        _repository
            .Setup(x => x.SearchAsync("doctor", "Cardiology", 1, 10))
            .ReturnsAsync(expected);

        var result = await _service.SearchAsync(
            "doctor",
            "Cardiology",
            1,
            10);

        Assert.Same(expected, result);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    public async Task SearchAsync_ShouldThrowArgumentException_WhenPageNumberIsInvalid(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchAsync(
                null,
                null,
                pageNumber,
                pageSize));

        _repository.Verify(
            x => x.SearchAsync(
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    public async Task SearchAsync_ShouldThrowArgumentException_WhenPageSizeIsInvalid(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchAsync(
                null,
                null,
                pageNumber,
                pageSize));

        _repository.Verify(
            x => x.SearchAsync(
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task SearchAsync_ShouldThrowArgumentException_WhenSearchTermExceedsLimit()
    {
        var searchTerm = new string('a', 101);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchAsync(
                searchTerm,
                null,
                1,
                10));

        _repository.Verify(
            x => x.SearchAsync(
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task SearchAsync_ShouldThrowArgumentException_WhenSpecializationExceedsLimit()
    {
        var specialization = new string('a', 151);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchAsync(
                null,
                specialization,
                1,
                10));

        _repository.Verify(
            x => x.SearchAsync(
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateMyProfileAsync_ShouldUpdateProfile_WhenDataIsValid()
    {
        var existingProfile = CreateProfile();
        var request = CreateUpdateRequest();
        var updatedProfile = CreateProfile();

        _repository
            .Setup(x => x.GetByUserIdAsync(1))
            .ReturnsAsync(existingProfile);

        _repository
            .Setup(x => x.UpdateAsync(1, request))
            .ReturnsAsync(updatedProfile);

        var result = await _service.UpdateMyProfileAsync(1, request);

        Assert.Same(updatedProfile, result);

        _repository.Verify(
            x => x.UpdateAsync(1, request),
            Times.Once);

        _repository.Verify(
            x => x.LicenseNumberExistsAsync(It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateMyProfileAsync_ShouldThrowKeyNotFound_WhenProfileDoesNotExist()
    {
        _repository
            .Setup(x => x.GetByUserIdAsync(1))
            .ReturnsAsync((DoctorProfileResponse?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.UpdateMyProfileAsync(
                1,
                CreateUpdateRequest()));

        _repository.Verify(
            x => x.UpdateAsync(
                It.IsAny<int>(),
                It.IsAny<UpdateDoctorProfileRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateMyProfileAsync_ShouldThrowConflict_WhenNewLicenseNumberAlreadyExists()
    {
        var existingProfile = CreateProfile(
            licenseNumber: "DOC-OLD");

        var request = CreateUpdateRequest(
            licenseNumber: "DOC-NEW");

        _repository
            .Setup(x => x.GetByUserIdAsync(1))
            .ReturnsAsync(existingProfile);

        _repository
            .Setup(x => x.LicenseNumberExistsAsync("DOC-NEW"))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.UpdateMyProfileAsync(1, request));

        _repository.Verify(
            x => x.UpdateAsync(
                It.IsAny<int>(),
                It.IsAny<UpdateDoctorProfileRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateMyProfileAsync_ShouldThrowInvalidOperation_WhenRepositoryReturnsNull()
    {
        var existingProfile = CreateProfile();
        var request = CreateUpdateRequest();

        _repository
            .Setup(x => x.GetByUserIdAsync(1))
            .ReturnsAsync(existingProfile);

        _repository
            .Setup(x => x.UpdateAsync(1, request))
            .ReturnsAsync((DoctorProfileResponse?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.UpdateMyProfileAsync(1, request));
    }
}
