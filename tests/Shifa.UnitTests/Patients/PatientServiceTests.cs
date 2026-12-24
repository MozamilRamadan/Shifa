
using Moq;
using Shifa.Application.DTOs.Patients;
using Shifa.Application.Interfaces.Patients;
using Shifa.Application.Services.Patients;

namespace Shifa.UnitTests.Patients;

public class PatientServiceTests
{
    private readonly Mock<IPatientRepository> _repository = new();
    private readonly PatientService _service;

    public PatientServiceTests()
    {
        _service = new PatientService(_repository.Object);
    }

    private static PatientProfileResponse CreateProfile()
    {
        return new PatientProfileResponse
        {
            PatientId = 1,
            DateOfBirth = new DateOnly(1995, 5, 10),
            Gender = "Male",
            BloodType = "O+",
            Address = "Cairo",
            EmergencyContactName = "Ahmed",
            EmergencyContactPhone = "01012345678"
        };
    }

    private static UpdatePatientProfileRequest CreateRequest()
    {
        return new UpdatePatientProfileRequest
        {
            DateOfBirth = new DateOnly(1995, 5, 10),
            Gender = "Male",
            BloodType = "O+",
            Address = "Cairo",
            EmergencyContactName = "Ahmed",
            EmergencyContactPhone = "01012345678"
        };
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnProfile_WhenProfileExists()
    {
        var profile = CreateProfile();

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(profile);

        var result = await _service.GetByIdAsync(1);

        Assert.Same(profile, result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenProfileDoesNotExist()
    {
        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((PatientProfileResponse?)null);

        var result = await _service.GetByIdAsync(1);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetMyProfileAsync_ShouldReturnProfile_WhenProfileExists()
    {
        var profile = CreateProfile();

        _repository
            .Setup(x => x.GetByUserIdAsync(1))
            .ReturnsAsync(profile);

        var result = await _service.GetMyProfileAsync(1);

        Assert.Same(profile, result);
    }

    [Fact]
    public async Task GetMyProfileAsync_ShouldReturnNull_WhenProfileDoesNotExist()
    {
        _repository
            .Setup(x => x.GetByUserIdAsync(1))
            .ReturnsAsync((PatientProfileResponse?)null);

        var result = await _service.GetMyProfileAsync(1);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateMyProfileAsync_ShouldReturnTrue_WhenUpdateSucceeds()
    {
        var request = CreateRequest();

        _repository
            .Setup(x => x.UpdateAsync(1, request))
            .ReturnsAsync(true);

        var result = await _service.UpdateMyProfileAsync(1, request);

        Assert.True(result);

        _repository.Verify(
            x => x.UpdateAsync(1, request),
            Times.Once);
    }

    [Fact]
    public async Task UpdateMyProfileAsync_ShouldReturnFalse_WhenPatientDoesNotExist()
    {
        var request = CreateRequest();

        _repository
            .Setup(x => x.UpdateAsync(1, request))
            .ReturnsAsync(false);

        var result = await _service.UpdateMyProfileAsync(1, request);

        Assert.False(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateMyProfileAsync_ShouldThrowArgumentException_WhenUserIdIsInvalid(
        int userId)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateMyProfileAsync(
                userId,
                CreateRequest()));

        _repository.Verify(
            x => x.UpdateAsync(
                It.IsAny<int>(),
                It.IsAny<UpdatePatientProfileRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateMyProfileAsync_ShouldThrowArgumentNullException_WhenRequestIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.UpdateMyProfileAsync(1, null!));

        _repository.Verify(
            x => x.UpdateAsync(
                It.IsAny<int>(),
                It.IsAny<UpdatePatientProfileRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateMyProfileAsync_ShouldThrowArgumentException_WhenDateOfBirthIsInFuture()
    {
        var request = CreateRequest();
        request.DateOfBirth = DateOnly.FromDateTime(
            DateTime.UtcNow.AddDays(1));

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateMyProfileAsync(1, request));

        _repository.Verify(
            x => x.UpdateAsync(
                It.IsAny<int>(),
                It.IsAny<UpdatePatientProfileRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateMyProfileAsync_ShouldAllowNullDateOfBirth()
    {
        var request = CreateRequest();
        request.DateOfBirth = null;

        _repository
            .Setup(x => x.UpdateAsync(1, request))
            .ReturnsAsync(true);

        var result = await _service.UpdateMyProfileAsync(1, request);

        Assert.True(result);

        _repository.Verify(
            x => x.UpdateAsync(1, request),
            Times.Once);
    }

    [Fact]
    public async Task UpdateMyProfileAsync_ShouldAllowTodayAsDateOfBirth()
    {
        var request = CreateRequest();
        request.DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow);

        _repository
            .Setup(x => x.UpdateAsync(1, request))
            .ReturnsAsync(true);

        var result = await _service.UpdateMyProfileAsync(1, request);

        Assert.True(result);
    }
}
