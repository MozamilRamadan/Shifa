
using Moq;
using Shifa.Application.DTOs.Users;
using Shifa.Application.Exceptions;
using Shifa.Application.Interfaces.Users;
using Shifa.Application.Services.Users;

namespace Shifa.UnitTests.Users;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly UserService _service;

    public UserServiceTests()
    {
        _service = new UserService(_repository.Object);
    }

    private static UserProfileResponse CreateProfile()
    {
        return new UserProfileResponse
        {
            UserId = 1,
            FirstName = "Ahmed",
            LastName = "Ali",
            Email = "ahmed@example.com",
            ProfileImageUrl = null,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    private static UpdateUserProfileRequest CreateUpdateRequest()
    {
        return new UpdateUserProfileRequest
        {
            FirstName = "Ahmed",
            LastName = "Ali"
        };
    }

    private static ChangePasswordRequest CreatePasswordRequest()
    {
        return new ChangePasswordRequest
        {
            CurrentPassword = "OldPassword123!",
            NewPassword = "NewPassword123!",
            ConfirmNewPassword = "NewPassword123!"
        };
    }

    // Get Profile

    [Fact]
    public async Task GetProfileAsync_ShouldReturnProfile_WhenUserExists()
    {
        var profile = CreateProfile();

        _repository.Setup(x => x.GetProfileAsync(1))
            .ReturnsAsync(profile);

        var result = await _service.GetProfileAsync(1);

        Assert.Same(profile, result);
    }

    [Fact]
    public async Task GetProfileAsync_ShouldThrowNotFound_WhenUserDoesNotExist()
    {
        _repository.Setup(x => x.GetProfileAsync(1))
            .ReturnsAsync((UserProfileResponse?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetProfileAsync(1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetProfileAsync_ShouldThrowArgumentException_WhenUserIdIsInvalid(
        int userId)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetProfileAsync(userId));

        _repository.Verify(
            x => x.GetProfileAsync(It.IsAny<int>()),
            Times.Never);
    }

    // Update Profile

    [Fact]
    public async Task UpdateProfileAsync_ShouldUpdateProfile_WhenRequestIsValid()
    {
        var request = CreateUpdateRequest();

        _repository.Setup(x => x.UpdateProfileAsync(1, request))
            .ReturnsAsync(true);

        await _service.UpdateProfileAsync(1, request);

        _repository.Verify(
            x => x.UpdateProfileAsync(1, request),
            Times.Once);
    }

    [Fact]
    public async Task UpdateProfileAsync_ShouldTrimNames_BeforeUpdating()
    {
        var request = new UpdateUserProfileRequest
        {
            FirstName = "  Ahmed  ",
            LastName = "  Ali  "
        };

        _repository.Setup(x => x.UpdateProfileAsync(
                1,
                It.IsAny<UpdateUserProfileRequest>()))
            .ReturnsAsync(true);

        await _service.UpdateProfileAsync(1, request);

        Assert.Equal("Ahmed", request.FirstName);
        Assert.Equal("Ali", request.LastName);

        _repository.Verify(
            x => x.UpdateProfileAsync(
                1,
                It.Is<UpdateUserProfileRequest>(r =>
                    r.FirstName == "Ahmed" &&
                    r.LastName == "Ali")),
            Times.Once);
    }

    [Fact]
    public async Task UpdateProfileAsync_ShouldThrowNotFound_WhenUserDoesNotExist()
    {
        var request = CreateUpdateRequest();

        _repository.Setup(x => x.UpdateProfileAsync(1, request))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateProfileAsync(1, request));
    }

    [Fact]
    public async Task UpdateProfileAsync_ShouldThrowArgumentNullException_WhenRequestIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.UpdateProfileAsync(1, null!));

        _repository.Verify(
            x => x.UpdateProfileAsync(
                It.IsAny<int>(),
                It.IsAny<UpdateUserProfileRequest>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateProfileAsync_ShouldThrowArgumentException_WhenUserIdIsInvalid(
        int userId)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateProfileAsync(
                userId,
                CreateUpdateRequest()));

        _repository.Verify(
            x => x.UpdateProfileAsync(
                It.IsAny<int>(),
                It.IsAny<UpdateUserProfileRequest>()),
            Times.Never);
    }

    [Theory]
    [InlineData("", "Ali")]
    [InlineData("   ", "Ali")]
    [InlineData("Ahmed", "")]
    [InlineData("Ahmed", "   ")]
    public async Task UpdateProfileAsync_ShouldThrowArgumentException_WhenNameIsMissing(
        string firstName,
        string lastName)
    {
        var request = new UpdateUserProfileRequest
        {
            FirstName = firstName,
            LastName = lastName
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateProfileAsync(1, request));

        _repository.Verify(
            x => x.UpdateProfileAsync(
                It.IsAny<int>(),
                It.IsAny<UpdateUserProfileRequest>()),
            Times.Never);
    }

    // Change Password

    [Fact]
    public async Task ChangePasswordAsync_ShouldChangePassword_WhenRequestIsValid()
    {
        var request = CreatePasswordRequest();

        _repository.Setup(x => x.ChangePasswordAsync(1, request))
            .Returns(Task.CompletedTask);

        await _service.ChangePasswordAsync(1, request);

        _repository.Verify(
            x => x.ChangePasswordAsync(1, request),
            Times.Once);
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldThrowArgumentNullException_WhenRequestIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.ChangePasswordAsync(1, null!));

        _repository.Verify(
            x => x.ChangePasswordAsync(
                It.IsAny<int>(),
                It.IsAny<ChangePasswordRequest>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ChangePasswordAsync_ShouldThrowArgumentException_WhenUserIdIsInvalid(
        int userId)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ChangePasswordAsync(
                userId,
                CreatePasswordRequest()));

        _repository.Verify(
            x => x.ChangePasswordAsync(
                It.IsAny<int>(),
                It.IsAny<ChangePasswordRequest>()),
            Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ChangePasswordAsync_ShouldThrowArgumentException_WhenCurrentPasswordIsMissing(
        string currentPassword)
    {
        var request = CreatePasswordRequest();
        request.CurrentPassword = currentPassword;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ChangePasswordAsync(1, request));

        _repository.Verify(
            x => x.ChangePasswordAsync(
                It.IsAny<int>(),
                It.IsAny<ChangePasswordRequest>()),
            Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ChangePasswordAsync_ShouldThrowArgumentException_WhenNewPasswordIsMissing(
        string newPassword)
    {
        var request = CreatePasswordRequest();
        request.NewPassword = newPassword;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ChangePasswordAsync(1, request));

        _repository.Verify(
            x => x.ChangePasswordAsync(
                It.IsAny<int>(),
                It.IsAny<ChangePasswordRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldThrowArgumentException_WhenConfirmationDoesNotMatch()
    {
        var request = CreatePasswordRequest();
        request.ConfirmNewPassword = "DifferentPassword123!";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ChangePasswordAsync(1, request));

        _repository.Verify(
            x => x.ChangePasswordAsync(
                It.IsAny<int>(),
                It.IsAny<ChangePasswordRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldThrowArgumentException_WhenNewPasswordEqualsCurrentPassword()
    {
        var request = CreatePasswordRequest();
        request.NewPassword = request.CurrentPassword;
        request.ConfirmNewPassword = request.CurrentPassword;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ChangePasswordAsync(1, request));

        _repository.Verify(
            x => x.ChangePasswordAsync(
                It.IsAny<int>(),
                It.IsAny<ChangePasswordRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldPropagateRepositoryException()
    {
        var request = CreatePasswordRequest();

        _repository.Setup(x => x.ChangePasswordAsync(1, request))
            .ThrowsAsync(new InvalidOperationException("Password update failed."));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ChangePasswordAsync(1, request));
    }
}
